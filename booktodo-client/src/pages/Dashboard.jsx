import { useContext } from "react";

import { AuthContext }
from "../context/AuthContext";

function Dashboard() {

    const { user } =
        useContext(AuthContext);

    return (

        <div style={{padding:"20px"}}>

            <h1>Dashboard</h1>

            <h3>
                Welcome {user?.username}
            </h3>

            <p>
                Role: {user?.role}
            </p>

        </div>
    );
}

export default Dashboard;