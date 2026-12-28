public static class Pages
{
    // «Сторінка результатів» на 64 КБ.
    public static byte[] Render(string query)
    {
        var page = new byte[64 * 1024];
        Array.Fill(page, (byte)' ');
        System.Text.Encoding.UTF8.GetBytes($"<h1>{query}</h1>", page);
        return page;
    }
}
