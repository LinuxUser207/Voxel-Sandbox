import javax.swing.*;
import java.awt.*;
import java.awt.event.*;

public class Main extends JPanel implements KeyListener, ActionListener {
    private final int fps = 60;
    private final Timer timer;

    private float x = 200, y = 200;
    private float vx = 0, vy = 0;
    private boolean left = false, right = false, jump = false;

    private final float moveSpeed = 200f; // pixels per second
    private final float gravity = 900f; // px/s^2
    private final float jumpVel = 360f;

    public Main() {
        setPreferredSize(new Dimension(800, 600));
        setBackground(new Color(135, 206, 235));
        setFocusable(true);
        addKeyListener(this);
        timer = new Timer(1000 / fps, this);
        timer.start();
    }

    @Override
    protected void paintComponent(Graphics g) {
        super.paintComponent(g);
        // ground
        g.setColor(new Color(100, 155, 80));
        g.fillRect(0, getHeight() - 100, getWidth(), 100);
        // player
        g.setColor(Color.RED);
        g.fillRect((int) x, (int) y, 32, 32);
    }

    @Override
    public void actionPerformed(ActionEvent e) {
        float dt = 1f / fps;
        vx = 0;
        if (left) vx -= moveSpeed;
        if (right) vx += moveSpeed;
        x += vx * dt;

        if (jump && isOnGround()) {
            vy = -jumpVel;
        }
        vy += gravity * dt;
        y += vy * dt;

        // simple ground collision
        float groundY = getHeight() - 100 - 32;
        if (y > groundY) {
            y = groundY;
            vy = 0;
        }

        repaint();
    }

    private boolean isOnGround() {
        return y >= getHeight() - 100 - 32 - 1;
    }

    @Override
    public void keyPressed(KeyEvent e) {
        int k = e.getKeyCode();
        if (k == KeyEvent.VK_A) left = true;
        if (k == KeyEvent.VK_D) right = true;
        if (k == KeyEvent.VK_SPACE) jump = true;
    }

    @Override
    public void keyReleased(KeyEvent e) {
        int k = e.getKeyCode();
        if (k == KeyEvent.VK_A) left = false;
        if (k == KeyEvent.VK_D) right = false;
        if (k == KeyEvent.VK_SPACE) jump = false;
    }

    @Override
    public void keyTyped(KeyEvent e) {}

    public static void main(String[] args) {
        JFrame f = new JFrame("Java WSAD Demo");
        f.setDefaultCloseOperation(JFrame.EXIT_ON_CLOSE);
        Main m = new Main();
        f.setContentPane(m);
        f.pack();
        f.setLocationRelativeTo(null);
        f.setVisible(true);
    }
}
