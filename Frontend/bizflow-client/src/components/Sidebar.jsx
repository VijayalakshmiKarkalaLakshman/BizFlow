
import "./Sidebar.css";
// function Sidebar() {
//     return (
//         <aside className="sidebar">
//             <h1>BizFlow</h1>
//             <ul>
//                 <li>Dashboard</li>
//                 <li>Products</li>
//                 <li>Customers</li>
//                 <li>Suppliers</li>
//                 <li>Purchase</li>
//                 <li>Sales</li>
//                 <li>Inventory</li>
//                 <li>Reports</li>
//             </ul>
//         </aside>
//     );
// }

const menuItems = ["Dashboard","Products","Customers","Suppliers","Purchase","Sales","Inventory","Reports"];

function Sidebar({onSelect})
{
    return(
        <aside className="sidebar">
            <h2>BizFlow</h2>
        
        <ul>
            {menuItems.map((menu) => (

                <li key={menu} onClick={() => onSelect(menu)}>{menu}</li>
                // <li key={menu}>{menu}</li>
            ))}
        </ul>
        </aside>
    );
}

//export default Sidebar;
export default Sidebar;