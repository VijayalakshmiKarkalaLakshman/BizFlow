import StatCard from "../components/StatCard";
import "./Dashboard.css"

function Dashboard()
{
    return(
            <main className="dashboard">
             <StatCard title="Total Products" value={25} />
             <StatCard title="Total Customers" value={25} />
             <StatCard title="Total Suppliers" value={25} />
             <StatCard title="Low Stock Items" value={25} />
            </main>
    );
}

export default Dashboard;