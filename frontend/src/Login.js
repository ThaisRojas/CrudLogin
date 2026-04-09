import { useState } from "react";
import "./App.css";

function Login() {
  const [user, setUser] = useState("");
  const [pass, setPass] = useState("");

  const handleLogin = async () => {
    const res = await fetch("http://localhost:5182/api/auth/login", {
      method: "POST",
      headers: {
        "Content-Type": "application/json"
      },
      body: JSON.stringify({
        username: user,
        password: pass
      })
    });

    if (res.ok) {
      const data = await res.json();
      localStorage.setItem("token", data.token);
      window.location.href = "/crud";
    } else {
      alert("Login incorrecto");
    }
  };

  return (
    <div className="container">
      <div className="card">
        <h2>INICIO</h2>

        <input
          placeholder="Usuario"
          onChange={e => setUser(e.target.value)}
        />

        <input
          type="password"
          placeholder="Contraseña"
          onChange={e => setPass(e.target.value)}
        />

        <button onClick={handleLogin}>
          Iniciar Sesión
        </button>
      </div>
    </div>
  );
}

export default Login;