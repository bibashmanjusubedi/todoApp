import { Link } from "react-router-dom";
import { useContext } from "react";
import { AuthContext } from "../context/AuthContext";

function Navbar() {

    const { user, logout } = useContext(AuthContext);

    return (
        <nav style={{
            display:"flex",
            gap:"20px",
            padding:"15px",
            background:"#222",
            color:"white"
        }}>

            <Link to="/" style={{color:"white"}}>
                Dashboard
            </Link>

            <Link to="/books" style={{color:"white"}}>
                Books
            </Link>

            {user ? (
                <>
                    <span>
                        {user.username} ({user.role})
                    </span>

                    <button onClick={logout}>
                        Logout
                    </button>
                </>
            ) : (
                <>
                    <Link to="/login" style={{color:"white"}}>
                        Login
                    </Link>

                    <Link to="/register" style={{color:"white"}}>
                        Register
                    </Link>
                </>
            )}

        </nav>
    );
}

export default Navbar;