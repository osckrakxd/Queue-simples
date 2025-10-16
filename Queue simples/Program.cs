using System;

// Definimos la clase Node primero, ya que la clase Queue la necesita.
public class Node
{
    // usamos propiedades para acceder a los datos.
    public object Data { get; set; }
    public Node Next { get; set; }

    public Node(object data)
    {
        this.Data = data;
        this.Next = null; // Por defecto, el siguiente es nulo..
    }
}

public class Queue
{
    private Node head; // Head no apunta a ningun nodo

    public Queue()
    {
        this.head = null;//cuando se inicia la cola head sera null
    }

    public bool IsEmpty()// Metodo para saber si la cola esta vacia
    {
        return this.head == null; // Regresa True si la cola esta vacia
    }

    public void Enqueue(object data)
    {
        Node new_node = new Node(data); // Creamos un nuevo nodo

        if (this.head != null) // Si la cola no esta vacia--es diferente a null
        {
            Node h = this.head; // Creamos el apuntador auxiliar h que apunta donde head
            while (h.Next != null) // Mientras el siguiente del nodo que apunta h no sea null
            {
                h = h.Next; // Movemos h al siguiente nodo
            }
            h.Next = new_node; // Cuando h llega al ultimo nodo, el siguiente de este es el nuevo nodo
        }
        else
        {
            this.head = new_node; // Si la cola esta vacia, head apunta al nuevo nodo
        }
    }

    public object Dequeue()
    {
        if (this.IsEmpty()) // Si la cola esta vacia
        {
            throw new Exception("La cola esta vacia"); // Lanzamos un error si esta vacia
        }
        object data = this.head.Data; // Guardamos el dato del nodo que apunta head
        this.head = this.head.Next; // Hacemos que head apunte al siguiente nodo
        return data; // Regresamos el dato del nodo que se elimino
    }

    public object Peek()
    {
        if (this.IsEmpty())
        {
            // si la cola esta empty lanzamos una excepcion
            throw new Exception("La cola esta vacia");
        }

        return this.head.Data; // Regresamos el dato del nodo que apunta head sin eliminarlo
    }
}

// En C#, el código que se ejecuta debe estar dentro del método Main.
class Program
{
    static void Main(string[] args)
    {
        Queue myQueue = new Queue(); // Creamos una instancia de la clase Queue. Instancia = objeto

        myQueue.Enqueue(1); // Agregamos elementos a la cola
        myQueue.Enqueue(2);
        myQueue.Enqueue(3);


        Console.WriteLine($"Primer elemento: {myQueue.Peek()}"); // Mostramos el primr elemento de la cola
        Console.WriteLine($"Elemento eliminado: {myQueue.Dequeue()}"); // lo eliminamos y mostramos el elemento eliminado
        Console.WriteLine($"Nuevo primer elemento: {myQueue.Peek()}"); // Mostramos el nuevo primer elemento de la cola
        Console.ReadKey();
    }
}