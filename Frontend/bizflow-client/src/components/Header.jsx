import  "./Header.css"
function header({title})
{
    return(
        <aside className="header">
        <h2>{title}</h2>
        <span>Welcome Admin</span>
        </aside>
    );
}

export default header;