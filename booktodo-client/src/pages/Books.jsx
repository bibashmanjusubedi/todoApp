import { useEffect, useState, useContext } from "react";

import API from "../services/api";
import BookCard from "../components/BookCard";
import { AuthContext } from "../context/AuthContext";

function Books() {

    const { user } =
        useContext(AuthContext);

    const [books, setBooks] =
        useState([]);

    const [newBook, setNewBook] =
        useState({
            title:"",
            author:"",
            genre:"",
            description:""
        });

    useEffect(() => {

        fetchBooks();

    }, []);

    const fetchBooks = async () => {

        try {

            const response =
                await API.get("/books");

            setBooks(response.data);

        } catch (err) {

            console.log(err);
        }
    };

    const handleChange = (e) => {

        setNewBook({
            ...newBook,
            [e.target.name]:
                e.target.value
        });
    };

    const addBook = async () => {

        try {

            await API.post(
                "/books",
                newBook
            );

            fetchBooks();

        } catch (err) {

            alert("Add failed");
        }
    };

    const deleteBook =
        async (id) => {

        try {

            await API.delete(
                `/books/${id}`
            );

            fetchBooks();

        } catch (err) {

            alert("Delete failed");
        }
    };

    return (

        <div style={{padding:"20px"}}>

            <h2>Books</h2>

            {user?.role === "Admin" && (

                <>

                    <h3>Add Book</h3>

                    <input
                        name="title"
                        placeholder="Title"
                        onChange={handleChange}
                    />

                    <br /><br />

                    <input
                        name="author"
                        placeholder="Author"
                        onChange={handleChange}
                    />

                    <br /><br />

                    <input
                        name="genre"
                        placeholder="Genre"
                        onChange={handleChange}
                    />

                    <br /><br />

                    <textarea
                        name="description"
                        placeholder="Description"
                        onChange={handleChange}
                    />

                    <br /><br />

                    <button
                        onClick={addBook}
                    >
                        Add Book
                    </button>

                    <hr />

                </>
            )}

            {books.map((book) => (

                <BookCard
                    key={book.id}
                    book={book}
                    onDelete={deleteBook}
                    isAdmin={
                        user?.role === "Admin"
                    }
                />
            ))}

        </div>
    );
}

export default Books;