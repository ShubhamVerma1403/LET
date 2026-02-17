using Koenig.Data;
using Koenig.Web.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

public partial class DataStorSetting
{
    public static ParentMenu GteParentMenu
    {
        get
        {
            if (HttpContext.Current != null)
                return (ParentMenu)HttpContext.Current.Application["ParentMenu"];
            return null;
        }
    }
    public static List<ChieldTopMenu> ChieldMenu(string Key)
    {
        if (HttpContext.Current != null)
            return (List<ChieldTopMenu>)HttpContext.Current.Application[Key];
        return null;
    }
    public static List<NewTechnologyModel> GetOrSetList(string Key)
    {

        if (HttpContext.Current != null)
            return (List<NewTechnologyModel>)HttpContext.Current.Application[Key];
        return null;
    }

}
















