/// <summary>
/// Represents the different types of tetrominoes used in Tetris.
/// </summary>
public enum TetrominoType
{
    /// <summary>
    /// The I tetromino.
    /// </summary>
    I,

    /// <summary>
    /// The O tetromino.
    /// </summary>
    O,

    /// <summary>
    /// The T tetromino.
    /// </summary>
    T,

    /// <summary>
    /// The S tetromino.
    /// </summary>
    S,

    /// <summary>
    /// The Z tetromino.
    /// </summary>
    Z,

    /// <summary>
    /// The J tetromino.
    /// </summary>
    J,

    /// <summary>
    /// The L tetromino.
    /// </summary>
    L
}

/// <summary>
/// Represents a tetromino piece in Tetris.
/// </summary>
public class Tetromino
{
    /// <summary>
    /// Gets the shape of the tetromino as a 2D boolean array.
    /// </summary>
    public bool[,] Shape { get; private set; }

    /// <summary>
    /// Gets the size of the tetromino (width/height).
    /// </summary>
    public int Size { get; private set; }

    /// <summary>
    /// Initializes a new instance of the <see cref="Tetromino"/> class with the specified shape.
    /// </summary>
    /// <param name="shape">The shape of the tetromino as a 2D boolean array.</param>
    private Tetromino(bool[,] shape)
    {
        Shape = shape;
        Size = shape.GetLength(0);
    }

    /// <summary>
    /// Creates a new tetromino of the specified type.
    /// </summary>
    /// <param name="type">The type of the tetromino to create.</param>
    /// <returns>A new instance of the <see cref="Tetromino"/> class.</returns>
    /// <exception cref="ArgumentException">Thrown when an invalid tetromino type is specified.</exception>
    public static Tetromino Create(TetrominoType type)
    {
        Tetromino outning;
        switch (type)
        {
            case TetrominoType.I:
                outning = new Tetromino(new bool[,] {
                    { false, false, false, false },
                    { true,  true,  true,  true },
                    { false, false, false, false },
                    { false, false, false, false }
                });
                break;
            case TetrominoType.O:
                outning = new Tetromino(new bool[,] {
                    { true, true },
                    { true, true }
                });
                break;
            case TetrominoType.T:
                outning = new Tetromino(new bool[,] {
                    { false, true, false },
                    { true,  true, true },
                    { false, false, false }
                });
                break;
            case TetrominoType.S:
                outning = new Tetromino(new bool[,] {
                    { false, true, true },
                    { true,  true, false },
                    { false, false, false }
                });
                break;
            case TetrominoType.Z:
                outning = new Tetromino(new bool[,] {
                    { true,  true, false },
                    { false, true, true },
                    { false, false, false }
                });
                break;
            case TetrominoType.J:
                outning = new Tetromino(new bool[,] {
                    { true,  false, false },
                    { true,  true,  true },
                    { false, false, false }
                });
                break;
            case TetrominoType.L:
                outning = new Tetromino(new bool[,] {
                    { false, false, true },
                    { true,  true,  true },
                    { false, false, false }
                });
                break;
            default:
                throw new ArgumentException("Invalid tetromino type.");
        }
        return outning;
    }

    /// <summary>
    /// Rotates the tetromino 90 degrees clockwise.
    /// </summary>
    /// <returns>A new instance of the <see cref="Tetromino"/> class representing the rotated tetromino.</returns>
    public Tetromino Rotate()
    {
        int size = Size;
        bool[,] rotated = new bool[size, size];

        for (int i = 0; i < size; i++)
        {
            for (int j = 0; j < size; j++)
            {
                rotated[j, size - 1 - i] = Shape[i, j];
            }
        }

        return new Tetromino(rotated);
    }
}
