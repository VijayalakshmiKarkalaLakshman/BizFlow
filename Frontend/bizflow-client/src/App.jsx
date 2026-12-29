import { useState } from "react";
//import heroImg from "./assets/hero.png";
//import reactLogo from "./assets/react.svg";
//import viteLogo from "./assets/vite.svg";
import "./App.css";
import Sidebar from "./components/Sidebar";

// function App() {
//   // State to maintain total product count
//   const [count, setCount] = useState(0);

//   // Add product
//   const addProduct = () => {
//     setCount((previousCount) => previousCount + 1);
//   };

//   // Remove product
//   const removeProduct = () => {
//     setCount((previousCount) => (previousCount > 0 ? previousCount - 1 : 0));
//   };

//   return (
//     <>
//       <h1>BizFlow - Product Management</h1>

//       {/* Display total products */}
//       <h2>Total Products: {count}</h2>

//       {/* Add Product Button */}
//       <button type="button" className="counter" onClick={addProduct}>
//         Add Product
//       </button>

//       {/* Remove Product Button */}
//       <button type="button" className="counter" onClick={removeProduct}>
//         Remove Product
//       </button>

//       <Sidebar/>

//       {/* Conditional Rendering */}
//       <div>
//         {count >= 10 ? (
//           <p>Stock limit reached!</p>
//         ) : count > 0 ? (
//           <p>Products available</p>
//         ) : (
//           <p>No products available</p>
//         )}
//       </div>
//     </>
//   );


// }

function App()
{
  return <Sidebar/> ;


}
export default App;
