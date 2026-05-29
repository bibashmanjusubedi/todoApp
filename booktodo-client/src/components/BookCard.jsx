function BookCard({
    book,
    onDelete,
    isAdmin
}) {

    return (

        <div
            style={{
                border:"1px solid #ccc",
                padding:"15px",
                marginBottom:"10px"
            }}
        >

            <h3>{book.title}</h3>

            <p>
                Author: {book.author}
            </p>

            <p>
                Genre: {book.genre}
            </p>

            <p>
                {book.description}
            </p>

            {isAdmin && (

                <button
                    onClick={() =>
                        onDelete(book.id)
                    }
                >
                    Delete
                </button>
            )}

        </div>
    );
}

export default BookCard;