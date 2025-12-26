using System;
using System.IO;
using System.Net.Sockets;
using System.Threading.Tasks;

public static class GameClient
{
    private static TcpClient client;
    private static StreamReader reader;
    private static StreamWriter writer;

    public static bool IsConnected => client != null && client.Connected;

    public static async Task<bool> ConnectAsync(string host, int port)
    {
        try
        {
            client = new TcpClient();
            await client.ConnectAsync(host, port);
            var ns = client.GetStream();
            reader = new StreamReader(ns);
            writer = new StreamWriter(ns) { AutoFlush = true };
            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }

    public static async Task<string> SendCommandAsync(string cmd)
    {
        if (!IsConnected) return "ERR NotConnected";
        try
        {
            await writer.WriteLineAsync(cmd);
            string resp = await reader.ReadLineAsync();
            return resp ?? "";
        }
        catch (Exception e)
        {
            return "ERR " + e.Message;
        }
    }

    public static void Close()
    {
        try { writer?.Close(); reader?.Close(); client?.Close(); } catch { }
        writer = null; reader = null; client = null;
    }
}
