import { BrowserRouter as Router, Routes, Route } from "react-router-dom";
import Login from "./Login";
import Crud from "./Crud";

function App() {
  return (
    <Router>
      <Routes>
        <Route path="/" element={<Login />} />
        <Route path="/crud" element={<Crud />} />
      </Routes>
    </Router>
  );
}

export default App;