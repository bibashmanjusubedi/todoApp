import { createContext, useState } from "react";

export const AuthContext = createContext();

export function AuthProvider({ children }) {

    const [user, setUser] = useState(() => {

        const saved = localStorage.getItem("user");

        return saved ? JSON.parse(saved) : null;
    });

    const login = (data) => {

        localStorage.setItem("token", data.token);

        localStorage.setItem(
            "user",
            JSON.stringify({
                username: data.username,
                role: data.role
            })
        );

        setUser({
            username: data.username,
            role: data.role
        });
    };

    const logout = () => {

        localStorage.removeItem("token");
        localStorage.removeItem("user");

        setUser(null);
    };

    return (
        <AuthContext.Provider
            value={{
                user,
                login,
                logout
            }}
        >
            {children}
        </AuthContext.Provider>
    );
}