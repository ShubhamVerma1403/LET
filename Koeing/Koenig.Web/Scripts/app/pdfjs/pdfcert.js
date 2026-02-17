(function () {
     
  
    let currentPageIndex = 0;
    let pageMode = 1;
    let cursorIndex = Math.floor(currentPageIndex / pageMode);
    let pdfInstance = null;
    let totalPagesCount = 0;
    let _pdfInstance = [];
    let _viewport = [];
    let  _totalPagesCount = [];

    var viewport = "";//document.querySelector("#viewport");
    window.initPDFViewer = function (pdfURL, view, pager,id) {

        pdfjsLib.getDocument(pdfURL).then(pdf => {
            viewport = document.querySelector(view);
            pdfInstance = pdf;
            totalPagesCount = pdf.numPages;
            initPager(pager);
            initPageMode();
            render(0);                      
            var obj = { id: id, pdf: pdf}
            _pdfInstance.push(obj);
            var obj1 = { id: id, viewport: viewport }
            _viewport.push(obj1);
            var obj2 = { id: id, totalPagesCount: pdf.numPages }
            _totalPagesCount.push(obj2);
            var page_count = "page_count_" + id;
            document.getElementById(page_count).innerText = pdf.numPages;
         
        });
    };

    function onPagerButtonsClick(event) {
         
        const action = event.target.getAttribute("data-pager");
        var _currentPageIndex = event.target.parentNode.children[2].value;
       
        var _Id = event.target.parentNode.id.split('_')[1];
        _currentPageIndex = Number(_currentPageIndex);
        var pagecount = _totalPagesCount.filter(function (number) {
            if (number.id == _Id) {
                 
                return number;
            }
        }); 
        var newtotalPagesCount = pagecount[0].totalPagesCount;
        if (action === "prev") {        

            //if (currentPageIndex === 0) {
            if (_currentPageIndex === 0) {
                return;
            }
            //currentPageIndex -= pageMode;

            //if (currentPageIndex < 0) {
            //  currentPageIndex = 0;
            //} 
            _currentPageIndex -= pageMode;
            if (_currentPageIndex < 0) {
                _currentPageIndex = 0;
            }
            event.target.parentNode.children[2].value = _currentPageIndex;
            var page_count = "page_num_" + _Id;
            document.getElementById(page_count).innerText = _currentPageIndex+1;
            Newrender(_currentPageIndex, _Id);
        }
        if (action === "next") {
            //if (currentPageIndex === totalPagesCount - 1) {
            //    return;
            //}
            //currentPageIndex += pageMode;
            //if (currentPageIndex > totalPagesCount - 1) {
            //    currentPageIndex = totalPagesCount - 1;
            //}
            if (_currentPageIndex === newtotalPagesCount - 1) {
                return;
            }
            _currentPageIndex += pageMode;
            if (_currentPageIndex > newtotalPagesCount - 1) {
                _currentPageIndex = newtotalPagesCount - 1;
            }
            event.target.parentNode.children[2].value = _currentPageIndex;
            var page_count = "page_num_" + _Id;
            document.getElementById(page_count).innerText = _currentPageIndex + 1;
            Newrender(_currentPageIndex, _Id);
        }
    }
    function initPager(_pager) {
       
        //const pager = document.querySelector("#pager");
        const pager = document.querySelector(_pager);
      
        pager.addEventListener("click", onPagerButtonsClick);
        return () => {
            pager.removeEventListener("click", onPagerButtonsClick);
        };
    }

    function onPageModeChange(event) {
      
        pageMode = Number(event.target.value);
        render(0);
    }
    function initPageMode() {      
        const input = document.querySelector("#page-mode input");
        input.setAttribute("max", totalPagesCount);
        input.addEventListener("change", onPageModeChange);
        return () => {
           
            input.removeEventListener("change", onPageModeChange);
        };
    }

    function render(_currentPageIndex) {
        
        cursorIndex = Math.floor(_currentPageIndex / pageMode);
        //cursorIndex = Math.floor(currentPageIndex / pageMode);
        const startPageIndex = cursorIndex * pageMode;
        const endPageIndex =
            startPageIndex + pageMode < totalPagesCount
                ? startPageIndex + pageMode - 1
                : totalPagesCount - 1;

        const renderPagesPromises = [];
        for (let i = startPageIndex; i <= endPageIndex; i++) {
            renderPagesPromises.push(pdfInstance.getPage(i + 1));
        }

        Promise.all(renderPagesPromises).then(pages => {

            //const pagesHTML = `<div style="width: ${ pageMode > 1 ? "50%" : "100%" }"><canvas></canvas></div>`.repeat(pages.length);
            const pagesHTML = `<div style="width: 100%"><canvas style="width: 100%"></canvas></div>`.repeat(pages.length);
            viewport.innerHTML = pagesHTML;
            pages.forEach(renderPage);
        });
    }
    function Newrender(_currentPageIndex,_Id) {


        var pagecount = _totalPagesCount.filter(function (number) {
            if (number.id == _Id) {
                 
                return number;
            }
        });

        var newtotalPagesCount = pagecount[0].totalPagesCount;


        cursorIndex = Math.floor(_currentPageIndex / pageMode);
        //cursorIndex = Math.floor(currentPageIndex / pageMode);
        const startPageIndex = cursorIndex * pageMode;
        const endPageIndex =
            startPageIndex + pageMode < newtotalPagesCount
                ? startPageIndex + pageMode - 1
                : newtotalPagesCount - 1;
        var ss = _pdfInstance.filter(function (number) {
            if (number.id == _Id) {
                return number;
            }
        });       
        var sss = ss[0].pdf;
        var viewportNew = "#viewport_" + _Id;
        const renderPagesPromises = [];
        for (let i = startPageIndex; i <= endPageIndex; i++) {
            //renderPagesPromises.push(pdfInstance.getPage(i + 1));           
            renderPagesPromises.push(sss.getPage(i + 1));   
        }

        Promise.all(renderPagesPromises).then(pages => {
          
        //const pagesHTML = `<div style="width: ${ pageMode > 1 ? "50%" : "100%" }"><canvas></canvas></div>`.repeat(pages.length);
            const pagesHTML = `<div style="width:100%"><canvas></canvas></div>`.repeat(pages.length);
            //viewport.innerHTML = pagesHTML;
            viewportNew.innerHTML = pagesHTML;
            pages.forEach(function (e) { newrenderPage(e, _Id) });
        });
    }
    function newrenderPage(page, _Id) {
    
        var _viewport1 = _viewport.filter(function (number) {
            if (number.id == _Id) {
                return number;
            }
        });
        _viewport1 = _viewport1[0].viewport;
        let pdfViewport = page.getViewport(2);
        //const container = viewport.children[page.pageIndex - cursorIndex * pageMode];
        const container = _viewport1.children[page.pageIndex - cursorIndex * pageMode];
      //  pdfViewport = page.getViewport(container.offsetWidth / pdfViewport.width);
        const canvas = container.children[0];
        const context = canvas.getContext("2d");
        canvas.height = pdfViewport.height;
        canvas.width = pdfViewport.width;
        page.render({
            canvasContext: context,
            viewport: pdfViewport
        });
    }
    function renderPage(page) {
       
        let pdfViewport = page.getViewport(2);
        const container = viewport.children[page.pageIndex - cursorIndex * pageMode];
       // pdfViewport = page.getViewport(container.offsetWidth / pdfViewport.width);
        const canvas = container.children[0];
        const context = canvas.getContext("2d");
        canvas.height = pdfViewport.height;
        canvas.width = pdfViewport.width;
        page.render({
            canvasContext: context,
            viewport: pdfViewport
        });
    }

})();
