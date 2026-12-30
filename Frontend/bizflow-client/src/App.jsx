
import {useState} from "react"; 
import Sidebar from "./components/Sidebar";
import Header from "./components/Header";
import Dashboard  from "./pages/Dashboard";
import Products from "./pages/Products";
import "./App.css";

function App() {

  const [activePage, setActivePage]=useState("Dashboard");

  return (
    <div className="app">
      <Sidebar onSelect={setActivePage} />
      <div className="main">
        <Header title={activePage}/>
          {activePage==="Dashboard" && <Dashboard />}
          {activePage==="Products" && <Products/>}
      </div>
     
    </div>
  );
}

export default App;
