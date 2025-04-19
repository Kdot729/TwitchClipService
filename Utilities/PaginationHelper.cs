namespace TwitchClipService.Utilities
{
    public static class PaginationHelper
    {
        public static bool IsValidPage(int page, long totalCount, int pageSize)
        {
            if (page < 1) return false;
                var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);

            return page <= totalPages;
        }

        public static int CalculatePageSkip(int page, int pageSize)
        {
            return (page - 1) * pageSize;
        }
    }
}
