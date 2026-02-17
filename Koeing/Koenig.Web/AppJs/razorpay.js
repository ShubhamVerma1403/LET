function razorpay(Payment) {

    var options = {
        "key": "rzp_live_0dHmzdWwAJRpnr", // Enter the Key ID generated from the Dashboard
        "amount": Payment.amount, // Amount is in currency subunits. Default currency is INR. Hence, 50000 refers to 50000 paise
        "currency": "INR",
        "name": "Koenig Solutions",
        "description": "Payment Transaction",
        "image": "https://www.koenig-solutions.com/img/kologo.png",
        "order_id": Payment.id, //This is a sample Order ID. Pass the `id` obtained in the response of Step 1
        "callback_url": "https://www.koenig-solutions.com/Home/Paymentsuccess",
        "prefill": {
            "name": Payment.name,
            "email": Payment.email
            //"contact": Payment.phone
        },
        "notes": {
            "address": "Razorpay Corporate Office"
        },
        "theme": {
            "color": "#000080"
        } 
    };

    var rzp1 = new Razorpay(options);
    rzp1.open();

}