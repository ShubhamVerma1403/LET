using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Koenig.Data;
using Koenig.Microsoft.Models;

namespace Koenig.Microsoft.Mapping
{
    public class MappingHelper
    {
        #region Course Master

        public static CourseDetailViewModel Translate(ProcMicrosoftCourse_Result courseModel)
        {
            CourseDetailViewModel courseView = new CourseDetailViewModel();

            if (courseModel == null)
            {
                return courseView;
            }

            courseView.CourseId = courseModel.CourseId;
            courseView.CourseName = courseModel.CourseName;
            courseView.CourseURL = courseModel.CourseURL;
            courseView.MetaTitle = courseModel.MetaTitle;
            courseView.MetaKeyword = courseModel.MetaKeyword;
            courseView.MetaDescription = courseModel.MetaDescription;
            courseView.OldIndiaFee = courseModel.OldIndiaFee;
            courseView.IndiaFee = courseModel.IndiaFee;
            courseView.OldDubaiFee = courseModel.OldDubaiFee;
            courseView.CourseIntro = courseModel.CourseIntro;
            courseView.CouseAudience = courseModel.CouseAudience;
            return courseView;
        }

        #endregion
    }
}