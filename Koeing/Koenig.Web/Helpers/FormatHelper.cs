using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

using System.Globalization;
using Microsoft.Practices.Unity.Configuration.ConfigurationHelpers;
using DateTimeOffset = System.DateTimeOffset;

namespace Koenig.Web.Helpers
{
    public static class FormatHelper
    {
        #region Fields

        /// <summary>Datetime min time ticks</summary>
        private static readonly long DatetimeMinTimeTicks = (new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).Ticks;

        /// <summary>_is number</summary>
        private static readonly Regex IsNumber = new Regex(@"^\d+$");

        private static readonly Dictionary<string, string> ColorPalette = new Dictionary<string, string>
        {
            {"green", "#51B258"},
            {"blue", "#539AD1"},
            {"red", "#F55753"},
            {"yellow", "#FDBA17"},
            {"cyan", "#0eb7a7"},
            {"orange", "#F28F43"},
            {"lime", "#8bbc21"},
            {"purple", "#492970"},
            {"faded_green", "#98d19c"},
            {"faded_blue", "#a3c9e7"},
            {"faded_red", "#fbb5b3"},
            {"faded_yellow", "#fed87c"},
            {"faded_cyan", "#6bf4e7"},
            {"faded_orange", "#f9c8a2"},
            {"faded_lime", "#bae360"},
            {"faded_purple", "#af8fd6"},
            {"gray", "#C0C0C0"},
            {"faded_gray", "#C9D1D7"}
        };

        #endregion Fields

        #region Methods
        public static string GetHighchartsColor(string colorKey)
        {
            var color = ColorPalette.GetOrNull(colorKey);
            return color ?? ColorPalette.GetOrNull("blue");
        }

        /// <summary>
        /// Similar to the VB function IsNumeric to test that the text the user
        /// has provided is a number only.
        /// </summary>
        /// <param name="theValue"></param>
        /// <returns></returns>
        public static bool IsInteger(string theValue)
        {
            Match m = IsNumber.Match(theValue);
            return m.Success;
        }
        /// <summary>
        /// Display a cost as currency if it has a value
        /// </summary>
        /// <param name="amount"></param>
        /// <returns></returns>
        public static string DisplayCurrency(this Decimal? amount)
        {
            if (amount != null)
            {
                return string.Format("{0:c}", amount);
            }
            return string.Empty;
        }

        public static string DisplayDate(this DateTime? dateTime)
        {
            if (!dateTime.HasValue)
            {
                return string.Empty;
            }

            return Convert.ToDateTime(dateTime.Value).DisplayDate();

        }

        /// <summary>
        /// Display the date in default short date format, optionally exclude the Year display which shows the month in Uppercase also
        /// </summary>
        /// <param name="dateTime"></param>
        /// <param name="includeYear"></param>
        /// <returns></returns>
        public static string DisplayDate(this DateTime dateTime, bool includeYear = true)
        {
            if (dateTime == DateTime.MinValue)
            {
                // if there no date set then show empty string
                // this can happen as the ViewModels have a not null datetime but the actual model has allow nulls.
                return string.Empty;
            }

            if (!includeYear)
            {
                return string.Format("{0:dd-MMM}", dateTime).ToUpper();
            }

            return string.Format("{0:dd-MMM-yyyy}", dateTime);
        }

        #endregion Methods



    }
}