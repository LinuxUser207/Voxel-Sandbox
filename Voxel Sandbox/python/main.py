import pygame
import sys

# Initialize Pygame
pygame.init()

# Constants
SCREEN_WIDTH = 800
SCREEN_HEIGHT = 600
BLOCK_SIZE = 40
GRID_WIDTH = SCREEN_WIDTH // BLOCK_SIZE
GRID_HEIGHT = SCREEN_HEIGHT // BLOCK_SIZE

# Colors
BLACK = (0, 0, 0)
WHITE = (255, 255, 255)
GREEN = (0, 255, 0)
BROWN = (139, 69, 19)

# World grid (0 = air, 1 = dirt, 2 = grass)
world = [[0 for _ in range(GRID_WIDTH)] for _ in range(GRID_HEIGHT)]

# Fill bottom with dirt
for x in range(GRID_WIDTH):
    for y in range(GRID_HEIGHT // 2, GRID_HEIGHT):
        world[y][x] = 1
    world[GRID_HEIGHT // 2][x] = 2  # grass on top

# Screen
screen = pygame.display.set_mode((SCREEN_WIDTH, SCREEN_HEIGHT))
pygame.display.set_caption("Voxel Sandbox - Pygame")

clock = pygame.time.Clock()

running = True
while running:
    for event in pygame.event.get():
        if event.type == pygame.QUIT:
            running = False
        elif event.type == pygame.MOUSEBUTTONDOWN:
            mx, my = pygame.mouse.get_pos()
            gx = mx // BLOCK_SIZE
            gy = my // BLOCK_SIZE
            if event.button == 1:  # left click: place
                world[gy][gx] = 1
            elif event.button == 3:  # right click: remove
                world[gy][gx] = 0

    # Draw
    screen.fill(BLACK)
    for y in range(GRID_HEIGHT):
        for x in range(GRID_WIDTH):
            if world[y][x] == 1:
                pygame.draw.rect(screen, BROWN, (x * BLOCK_SIZE, y * BLOCK_SIZE, BLOCK_SIZE, BLOCK_SIZE))
            elif world[y][x] == 2:
                pygame.draw.rect(screen, GREEN, (x * BLOCK_SIZE, y * BLOCK_SIZE, BLOCK_SIZE, BLOCK_SIZE))

    pygame.display.flip()
    clock.tick(60)

pygame.quit()
sys.exit()