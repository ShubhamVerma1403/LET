using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Koenig.Web.Helpers
{
    /// <summary>
    /// Helper class for Learnova UI routing and configuration.
    /// Used to determine if a user should be redirected to the new Learnova UI
    /// based on their ClientId and Mode.
    /// </summary>
    public static class LearnovaHelper
    {
        // Test user configuration - Initially restricted to single test user
        private const int TEST_CLIENT_ID = 7468047;

        // Flexi/ILO Mode identifier
        private const string FLEXI_MODE = "21";

        /// <summary>
        /// Determines if the user should be shown the new Learnova UI.
        /// Currently restricted to test user (ClientId: 7468047) with Mode 21.
        /// </summary>
        /// <param name="clientId">The client/student ID</param>
        /// <param name="mode">The training mode from assignment</param>
        /// <returns>True if user should see Learnova UI, false otherwise</returns>
        public static bool ShouldUseLearnovaUI(int clientId, string mode)
        {
            // Check if this is the test user with Flexi mode
            if (clientId == TEST_CLIENT_ID && mode == FLEXI_MODE)
            {
                return true;
            }

            return false;
        }

        /// <summary>
        /// Overload to handle nullable clientId
        /// </summary>
        public static bool ShouldUseLearnovaUI(int? clientId, string mode)
        {
            if (!clientId.HasValue)
                return false;

            return ShouldUseLearnovaUI(clientId.Value, mode);
        }

        /// <summary>
        /// Check if a specific mode is eligible for Learnova UI.
        /// Can be expanded to include additional modes in the future.
        /// </summary>
        /// <param name="mode">The training mode</param>
        /// <returns>True if mode is eligible for Learnova UI</returns>
        public static bool IsLearnovaEligibleMode(string mode)
        {
            return mode == FLEXI_MODE;
        }

        /// <summary>
        /// Check if a client is in the Learnova test group.
        /// Can be expanded to check against a database list or configuration.
        /// </summary>
        /// <param name="clientId">The client/student ID</param>
        /// <returns>True if client is in test group</returns>
        public static bool IsLearnovaTestUser(int clientId)
        {
            // Currently single test user
            // Future: Could check against database table or config setting
            return clientId == TEST_CLIENT_ID;
        }

        /// <summary>
        /// Gets the list of client IDs currently in the Learnova test group.
        /// Useful for admin/debugging purposes.
        /// </summary>
        /// <returns>List of test client IDs</returns>
        public static List<int> GetLearnovaTestUsers()
        {
            // Currently returns single test user
            // Future: Could return from database or config
            return new List<int> { TEST_CLIENT_ID };
        }

        /// <summary>
        /// Gets the list of modes eligible for Learnova UI.
        /// </summary>
        /// <returns>List of eligible mode strings</returns>
        public static List<string> GetLearnovaEligibleModes()
        {
            return new List<string> { FLEXI_MODE };
        }
    }
}
