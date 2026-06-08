const http = require('http');
const fs = require('fs');
const path = require('path');

const PORT = 5000;
const DB_FILE = path.join(__dirname, 'mock-db.json');

// Initialize DB if not exists
if (!fs.existsSync(DB_FILE)) {
    fs.writeFileSync(DB_FILE, JSON.stringify({ users: [], tasks: [] }, null, 2));
}

const readDb = () => JSON.parse(fs.readFileSync(DB_FILE, 'utf8'));
const writeDb = (data) => fs.writeFileSync(DB_FILE, JSON.stringify(data, null, 2));

const server = http.createServer((req, res) => {
    // CORS Headers
    res.setHeader('Access-Control-Allow-Origin', 'http://localhost:4200');
    res.setHeader('Access-Control-Allow-Methods', 'GET, POST, PUT, DELETE, OPTIONS, PATCH');
    res.setHeader('Access-Control-Allow-Headers', 'Content-Type, Authorization');
    res.setHeader('Access-Control-Allow-Credentials', 'true');

    if (req.method === 'OPTIONS') {
        res.writeHead(204);
        res.end();
        return;
    }

    let body = '';
    req.on('data', chunk => { body += chunk.toString(); });
    req.on('end', () => {
        const db = readDb();
        const url = req.url;

        // Login
        if (url === '/api/auth/login' && req.method === 'POST') {
            const { email, password } = JSON.parse(body);
            const user = db.users.find(u => u.email === email && u.password === password);
            if (user) {
                res.writeHead(200, { 'Content-Type': 'application/json' });
                res.end(JSON.stringify({
                    token: 'mock-jwt-token-' + Date.now(),
                    expiresIn: 3600,
                    user: { id: user.id, email: user.email, firstName: user.firstName, lastName: user.lastName, role: 'User' }
                }));
            } else {
                res.writeHead(401, { 'Content-Type': 'application/json' });
                res.end(JSON.stringify({ message: 'Invalid email or password.' }));
            }
        }
        // Register
        else if (url === '/api/auth/register' && req.method === 'POST') {
            const userData = JSON.parse(body);
            if (db.users.find(u => u.email === userData.email)) {
                res.writeHead(400, { 'Content-Type': 'application/json' });
                res.end(JSON.stringify({ message: 'Email already exists.' }));
            } else {
                const newUser = { ...userData, id: 'user-' + Date.now() };
                delete newUser.confirmPassword;
                db.users.push(newUser);
                writeDb(db);
                res.writeHead(200, { 'Content-Type': 'application/json' });
                res.end(JSON.stringify({
                    token: 'mock-jwt-token-' + Date.now(),
                    user: { id: newUser.id, email: newUser.email, firstName: newUser.firstName, lastName: newUser.lastName }
                }));
            }
        }
        // Get Tasks
        else if (url === '/api/tasks' && req.method === 'GET') {
            res.writeHead(200, { 'Content-Type': 'application/json' });
            res.end(JSON.stringify(db.tasks));
        }
        // Create Task
        else if (url === '/api/tasks' && req.method === 'POST') {
            const task = JSON.parse(body);
            const newTask = { ...task, id: 'task-' + Date.now(), createdAt: new Date().toISOString() };
            db.tasks.push(newTask);
            writeDb(db);
            res.writeHead(201, { 'Content-Type': 'application/json' });
            res.end(JSON.stringify(newTask));
        }
        // Update Task
        else if (url.match(/^\/api\/tasks\/([^/]+)$/) && req.method === 'PUT') {
            const id = url.match(/^\/api\/tasks\/([^/]+)$/)[1];
            const updatedTask = JSON.parse(body);
            const index = db.tasks.findIndex(t => t.id === id);
            if (index !== -1) {
                db.tasks[index] = { ...db.tasks[index], ...updatedTask, id };
                writeDb(db);
                res.writeHead(200, { 'Content-Type': 'application/json' });
                res.end(JSON.stringify(db.tasks[index]));
            } else {
                res.writeHead(404, { 'Content-Type': 'application/json' });
                res.end(JSON.stringify({ message: 'Not found' }));
            }
        }
        // Delete Task
        else if (url.match(/^\/api\/tasks\/([^/]+)$/) && req.method === 'DELETE') {
            const id = url.match(/^\/api\/tasks\/([^/]+)$/)[1];
            const index = db.tasks.findIndex(t => t.id === id);
            if (index !== -1) {
                db.tasks.splice(index, 1);
                writeDb(db);
                res.writeHead(204);
                res.end();
            } else {
                res.writeHead(404, { 'Content-Type': 'application/json' });
                res.end(JSON.stringify({ message: 'Not found' }));
            }
        }
        // Patch Task Status
        else if (url.match(/^\/api\/tasks\/([^/]+)\/status$/) && req.method === 'PATCH') {
            const id = url.match(/^\/api\/tasks\/([^/]+)\/status$/)[1];
            const { status } = JSON.parse(body);
            const index = db.tasks.findIndex(t => t.id === id);
            if (index !== -1) {
                db.tasks[index].status = status;
                writeDb(db);
                res.writeHead(200, { 'Content-Type': 'application/json' });
                res.end(JSON.stringify(db.tasks[index]));
            } else {
                res.writeHead(404, { 'Content-Type': 'application/json' });
                res.end(JSON.stringify({ message: 'Not found' }));
            }
        }
        else {
            res.writeHead(404);
            res.end();
        }
    });
});

server.listen(PORT, () => {
    console.log(`Mock API running at http://localhost:${PORT}`);
});
