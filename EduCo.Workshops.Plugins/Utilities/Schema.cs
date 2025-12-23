namespace EduCo.Workshops.Plugins.Utilities
{
    internal static class Schema
    {
        internal const string PreImageName = "PreImage";

        internal static class Workshop
        {
            public const string LogicalName = "educo_workshop";
            public const string Id = "educo_workshopid";
            public const string MaxParticipants = "educo_maxparticipants";
            public const string CurrentParticipants = "educo_currentparticipants";
            public const string WorkshopDate = "educo_workshopdate";
        }

        internal static class Registration
        {
            public const string LogicalName = "educo_workshopregistration";
            public const string Id = "educo_workshopregistrationid";
            public const string WorkshopLookup = "educo_workshopid";
            public const string ContactLookup = "educo_contactid";
        }
    }
}
