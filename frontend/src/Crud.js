import "./App.css";

function Crud() {
  const token = localStorage.getItem("token");

  if (!token) {
    return <h2>No autorizado</h2>;
  }

  return (
    <div className="crud-container">
      <h1 className="crud-title">CRUD PROTEGIDO</h1>
    </div>
  );
}

export default Crud;