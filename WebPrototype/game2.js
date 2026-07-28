const canvas = document.getElementById('gameCanvas');
const ctx = canvas.getContext('2d');

function resize() {
    canvas.width = window.innerWidth;
    canvas.height = window.innerHeight;
}
window.addEventListener('resize', resize);
resize();

const playerImg = new Image();
playerImg.src = 'player.jpg';
const enemyImg = new Image();
enemyImg.src = 'enemy.jpg';

// Input Handling
const keys = { w: false, a: false, s: false, d: false, shift: false };
const mouse = { x: 0, y: 0, click: false };

window.addEventListener('keydown', e => {
    if (e.key.toLowerCase() in keys) keys[e.key.toLowerCase()] = true;
    if (e.key === 'Shift') keys.shift = true;
});
window.addEventListener('keyup', e => {
    if (e.key.toLowerCase() in keys) keys[e.key.toLowerCase()] = false;
    if (e.key === 'Shift') keys.shift = false;
});
window.addEventListener('mousemove', e => {
    mouse.x = e.clientX;
    mouse.y = e.clientY;
});
window.addEventListener('mousedown', () => mouse.click = true);
window.addEventListener('mouseup', () => mouse.click = false);

// Game Objects
const player = {
    x: canvas.width / 2,
    y: canvas.height / 2,
    radius: 15,
    speed: 3,
    runSpeed: 6,
    health: 100,
    stamina: 100,
    color: '#66fcf1'
};

const enemies = [
    { x: window.innerWidth / 2 - 150, y: window.innerHeight / 2 - 150, radius: 15, state: 'patrol', color: '#ff0044', viewAngle: 1.5, viewRadius: 200, angle: 0 },
    { x: window.innerWidth / 2 + 150, y: window.innerHeight / 2 + 150, radius: 15, state: 'patrol', color: '#ff0044', viewAngle: 1.5, viewRadius: 200, angle: Math.PI }
];

const projectiles = [];

// Game Loop
function update() {
    // Player Movement
    let currentSpeed = keys.shift && player.stamina > 0 ? player.runSpeed : player.speed;
    let dx = 0, dy = 0;
    
    if (keys.w) dy -= currentSpeed;
    if (keys.s) dy += currentSpeed;
    if (keys.a) dx -= currentSpeed;
    if (keys.d) dx += currentSpeed;

    // Normalize diagonal movement
    if (dx !== 0 && dy !== 0) {
        let length = Math.sqrt(dx*dx + dy*dy);
        dx = (dx / length) * currentSpeed;
        dy = (dy / length) * currentSpeed;
    }

    player.x += dx;
    player.y += dy;

    // Stamina logic
    if (keys.shift && (dx !== 0 || dy !== 0)) {
        player.stamina = Math.max(0, player.stamina - 0.5);
    } else {
        player.stamina = Math.min(100, player.stamina + 0.3);
    }

    // Shooting
    if (mouse.click) {
        let angle = Math.atan2(mouse.y - player.y, mouse.x - player.x);
        projectiles.push({
            x: player.x,
            y: player.y,
            vx: Math.cos(angle) * 10,
            vy: Math.sin(angle) * 10,
            life: 100
        });
        mouse.click = false; // Simple single fire
    }

    // Update Projectiles
    for (let i = projectiles.length - 1; i >= 0; i--) {
        let p = projectiles[i];
        p.x += p.vx;
        p.y += p.vy;
        p.life--;
        if (p.life <= 0) {
            projectiles.splice(i, 1);
        }
    }

    // AI Logic (Simple spin for patrol)
    enemies.forEach(enemy => {
        enemy.angle += 0.02;
        
        // Very basic vision check
        let dist = Math.hypot(player.x - enemy.x, player.y - enemy.y);
        if (dist < enemy.viewRadius) {
            let angleToPlayer = Math.atan2(player.y - enemy.y, player.x - enemy.x);
            let angleDiff = Math.abs(angleToPlayer - enemy.angle);
            // Normalize angle diff
            while (angleDiff > Math.PI) angleDiff -= Math.PI * 2;
            angleDiff = Math.abs(angleDiff);

            if (angleDiff < enemy.viewAngle / 2) {
                enemy.state = 'chase';
                enemy.color = '#ff5555';
            }
        }
    });

    // Update HUD
    document.getElementById('health-fill').style.width = player.health + '%';
    document.getElementById('stamina-fill').style.width = player.stamina + '%';
}

function draw() {
    // Clear screen
    ctx.fillStyle = '#0b0c10';
    ctx.fillRect(0, 0, canvas.width, canvas.height);

    // Grid background
    ctx.strokeStyle = '#1f2833';
    ctx.lineWidth = 1;
    for(let i=0; i<canvas.width; i+=50) {
        ctx.beginPath(); ctx.moveTo(i, 0); ctx.lineTo(i, canvas.height); ctx.stroke();
    }
    for(let i=0; i<canvas.height; i+=50) {
        ctx.beginPath(); ctx.moveTo(0, i); ctx.lineTo(canvas.width, i); ctx.stroke();
    }

    // Draw Enemies & Vision Cones
    enemies.forEach(enemy => {
        // Vision Cone
        ctx.beginPath();
        ctx.moveTo(enemy.x, enemy.y);
        ctx.arc(enemy.x, enemy.y, enemy.viewRadius, enemy.angle - enemy.viewAngle/2, enemy.angle + enemy.viewAngle/2);
        ctx.lineTo(enemy.x, enemy.y);
        ctx.fillStyle = enemy.state === 'chase' ? 'rgba(255, 0, 68, 0.2)' : 'rgba(255, 255, 255, 0.1)';
        ctx.fill();

        // Enemy Body (Image)
        let imgRadius = enemy.radius * 1.5;
        ctx.save();
        ctx.beginPath();
        ctx.arc(enemy.x, enemy.y, imgRadius, 0, Math.PI * 2);
        if (enemy.state === 'chase') {
            ctx.strokeStyle = '#ff5555';
            ctx.lineWidth = 3;
            ctx.stroke();
        }
        ctx.clip();
        ctx.translate(enemy.x, enemy.y);
        ctx.rotate(enemy.angle + Math.PI/2);
        if (enemyImg.complete && enemyImg.naturalHeight > 0) {
            ctx.drawImage(enemyImg, -imgRadius, -imgRadius, imgRadius*2, imgRadius*2);
        } else {
            ctx.fillStyle = enemy.color;
            ctx.fillRect(-imgRadius, -imgRadius, imgRadius*2, imgRadius*2);
        }
        ctx.restore();
    });

    // Draw Projectiles
    ctx.fillStyle = '#66fcf1';
    projectiles.forEach(p => {
        ctx.beginPath();
        ctx.arc(p.x, p.y, 4, 0, Math.PI * 2);
        ctx.fill();
    });

    // Draw Player (Image)
    let pRadius = player.radius * 1.5;
    ctx.save();
    ctx.beginPath();
    ctx.arc(player.x, player.y, pRadius, 0, Math.PI * 2);
    ctx.shadowBlur = 10;
    ctx.shadowColor = player.color;
    ctx.strokeStyle = '#66fcf1';
    ctx.lineWidth = 2;
    ctx.stroke();
    ctx.clip();
    
    ctx.translate(player.x, player.y);
    let aimAngle = Math.atan2(mouse.y - player.y, mouse.x - player.x);
    ctx.rotate(aimAngle + Math.PI/2);
    
    if (playerImg.complete && playerImg.naturalHeight > 0) {
        ctx.drawImage(playerImg, -pRadius, -pRadius, pRadius*2, pRadius*2);
    } else {
        ctx.fillStyle = player.color;
        ctx.fillRect(-pRadius, -pRadius, pRadius*2, pRadius*2);
    }
    ctx.restore();
}

function loop() {
    update();
    draw();
    requestAnimationFrame(loop);
}

loop();
