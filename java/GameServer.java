import java.io.*;
import java.net.*;
import java.util.concurrent.*;
import java.util.*;

// Very small TCP-based gameplay server stub.
// Clients can connect and send simple commands (newline-terminated):
// SET x y z id
// GET x y z
// The server logs and replies with OK or a value. This can be extended
// with mob logic, crafting, and authoritative gameplay rules.

public class GameServer {
    private static final int PORT = 5555;
    private final ExecutorService pool = Executors.newCachedThreadPool();

    public void start() throws IOException {
        ServerSocket ss = new ServerSocket(PORT);
        System.out.println("GameServer listening on port " + PORT);
        while (true) {
            Socket s = ss.accept();
            pool.execute(() -> handleClient(s));
        }
    }

    private void handleClient(Socket s) {
        System.out.println("Client connected: " + s.getRemoteSocketAddress());
        try (BufferedReader r = new BufferedReader(new InputStreamReader(s.getInputStream()));
             PrintWriter w = new PrintWriter(s.getOutputStream(), true)) {
            String line;
            while ((line = r.readLine()) != null) {
                String resp = process(line.trim());
                w.println(resp);
            }
        } catch (IOException e) {
            System.out.println("Client error: " + e.getMessage());
        }
    }

    // very small in-memory block storage for demo
    private final int WORLD_W = 128, WORLD_H = 64, WORLD_D = 128;
    private final byte[] blocks = new byte[WORLD_W * WORLD_H * WORLD_D];

    // simple mob storage: id -> (x,y,z,type)
    private final Map<Integer, Mob> mobs = new ConcurrentHashMap<>();
    private int nextMobId = 1;

    private static class Mob {
        int id, x, y, z, type; // type: 0=hostile, 1=passive
        Mob(int id, int x, int y, int z, int type) { this.id=id; this.x=x; this.y=y; this.z=z; this.type=type; }
    }

    private int idx(int x, int y, int z) { return (z * WORLD_H + y) * WORLD_W + x; }

    private String process(String cmd) {
        try {
            if (cmd.length() == 0) return "ERR Empty";
            String[] parts = cmd.split(" ");
            if (parts[0].equalsIgnoreCase("SET") && parts.length >= 5) {
                int x = Integer.parseInt(parts[1]);
                int y = Integer.parseInt(parts[2]);
                int z = Integer.parseInt(parts[3]);
                int id = Integer.parseInt(parts[4]);
                if (inBounds(x,y,z)) {
                    blocks[idx(x,y,z)] = (byte)id;
                    return "OK";
                } else return "ERR OOB";
            } else if (parts[0].equalsIgnoreCase("GET") && parts.length >= 4) {
                int x = Integer.parseInt(parts[1]);
                int y = Integer.parseInt(parts[2]);
                int z = Integer.parseInt(parts[3]);
                if (inBounds(x,y,z)) {
                    return Integer.toString(blocks[idx(x,y,z)] & 0xFF);
                } else return "ERR OOB";
            } else if (parts[0].equalsIgnoreCase("SPAWN_MOB") && parts.length >= 5) {
                int x = Integer.parseInt(parts[1]);
                int y = Integer.parseInt(parts[2]);
                int z = Integer.parseInt(parts[3]);
                int type = Integer.parseInt(parts[4]);
                if (inBounds(x,y,z)) {
                    int id = nextMobId++;
                    mobs.put(id, new Mob(id, x, y, z, type));
                    return "MOB " + id;
                } else return "ERR OOB";
            } else if (parts[0].equalsIgnoreCase("KILL_MOB") && parts.length >= 2) {
                int id = Integer.parseInt(parts[1]);
                if (mobs.remove(id) != null) return "OK";
                else return "ERR NoMob";
            } else if (parts[0].equalsIgnoreCase("GET_MOBS")) {
                StringBuilder sb = new StringBuilder();
                for (Mob m : mobs.values()) {
                    sb.append(m.id).append(" ").append(m.x).append(" ").append(m.y).append(" ").append(m.z).append(" ").append(m.type).append(";");
                }
                return sb.toString();
            } else if (parts[0].equalsIgnoreCase("PING")) {
                return "PONG";
            }
            return "ERR Unknown";
        } catch (Exception e) {
            return "ERR " + e.getMessage();
        }
    }

    private boolean inBounds(int x,int y,int z) {
        return x>=0 && x<WORLD_W && y>=0 && y<WORLD_H && z>=0 && z<WORLD_D;
    }

    public static void main(String[] args) throws IOException {
        new GameServer().start();
    }
}
