import { useState } from "react";
import "./Products.css";


const sampleProducts = [

    { id: 1, code: "P001", name: "Notebook", category: "Stationery", unit: "bunch", sellingprice: 250 },
    { id: 2, code: "P002", name: "Blue Pen", category: "Stationery", unit: "box", sellingprice: 150 },
    { id: 3, code: "P003", name: "USB Cable", category: "Electronics", unit: "piece", sellingprice: 350 },
];


function Products() {
    const [products, setProducts] = useState(sampleProducts);

    const [form, setForm] = useState({ code: "", name: "" });

    function handleChange(e) {
        setForm({ ...form, [e.target.name]: e.target.value });
    }

    function handleSubmit(e) {
        e.preventDefault();

        if (products.some((product) => product.code.toLowerCase() == form.code.toLocaleLowerCase())) {
            alert("Product code already exists");
        }
        else {
            setProducts([...products, { id: Date.now(), ...form }]);
            setForm({ code: "", name: "", category: "", unit: "", sellingprice: "" });
        }

    }

    function handleDelete(id) {
        const confirmed = window.confirm("Delete this product?")
        if (!confirmed) {
            return;
        }
        else {
            setProducts(products.filter((product) => product.id !== id));
        }

    }

    return (
        <main className="products">

            <form onSubmit={handleSubmit}>
                <input name="code" placeholder="Code" value={form.code} onChange={handleChange} required />
                <input name="name" placeholder="Name" value={form.name} onChange={handleChange} required />
                <input name="category" placeholder="Category" value={form.category} onChange={handleChange} required />
                <input name="unit" placeholder="Unit" value={form.unit} onChange={handleChange} required />
                <input name="sellingprice" placeholder="SellingPrice" value={form.sellingprice} onChange={handleChange} required />
                <button type="submit">Add Product</button>
            </form>

            <table>
                <thead>
                    <tr>
                        <th>Code</th>
                        <th>Name</th>
                        <th>Category</th>
                        <th>Unit</th>
                        <th>Selling Price</th>
                        <th></th>
                    </tr>
                </thead>
                <tbody>
                    {products.map((product) => (
                        <tr key={product.id}>
                            <td>{product.code}</td>
                            <td>{product.name}</td>
                            <td>{product.category}</td>
                            <td>{product.unit}</td>
                            <td>{product.sellingprice}</td>
                            <td>
                                <button type="button" onClick={() => handleDelete(product.id)} >Delete</button>
                            </td>
                        </tr>
                    )

                    )}
                </tbody>
            </table>
        </main>

    );
}



export default Products;