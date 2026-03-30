const API = "https://localhost:7159/api";

// 🔐 REGISTER
async function register() {
    const name = document.getElementById("name").value;
    const email = document.getElementById("email").value;
    const password = document.getElementById("password").value;

    const res = await fetch(`${API}/auth/register`, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ name, email, password })
    });

    const data = await res.json();
    alert("Registered Successfully");
    window.location.href = "login.html";
}

// 🔐 LOGIN
async function login() {
    const email = document.getElementById("email").value;
    const password = document.getElementById("password").value;

    const res = await fetch(`${API}/auth/login`, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ email, password })
    });

    const data = await res.json();

    localStorage.setItem("token", data.token);

    window.location.href = "/Home/Dashboard";
}

// ➕ CREATE TODO
async function createTodo() {
    const token = localStorage.getItem("token");

    const title = document.getElementById("title").value;
    const description = document.getElementById("desc").value;

    await fetch(`${API}/todo`, {
        method: "POST",
        headers: {
            "Content-Type": "application/json",
            "Authorization": `Bearer ${token}`
        },
        body: JSON.stringify({ title, description })
    });

    loadTodos();
}

// 📥 LOAD TODOS
async function loadTodos() {
    const token = localStorage.getItem("token");

    const res = await fetch(`${API}/todo`, {
        headers: {
            "Authorization": `Bearer ${token}`
        }
    });

    const data = await res.json();

    const list = document.getElementById("todoList");
    list.innerHTML = "";

    data.data.forEach(todo => {
        list.innerHTML += `
      <li class="list-group-item d-flex justify-content-between">
        <div>
          <b>${todo.title}</b><br>
          ${todo.description}
        </div>
        <button class="btn btn-danger btn-sm" onclick="deleteTodo(${todo.id})">Delete</button>
      </li>
    `;
    });
}

// ❌ DELETE TODO
async function deleteTodo(id) {
    const token = localStorage.getItem("token");

    await fetch(`${API}/todo/${id}`, {
        method: "DELETE",
        headers: {
            "Authorization": `Bearer ${token}`
        }
    });

    loadTodos();
}

// 🔄 AUTO LOAD
if (window.location.pathname.toLowerCase().includes("/home/dashboard")) {
    loadTodos();
}
function searchTodo() { }