/** 
Author: John Anakin Injug
Date created: 3/25/25

Description: This class makes a Queue Data Structure
this class has methods such as:
   enqueue()
   dequeue()
   display()
   
Author's note: 
I included the main method here so the viewer can
run this directly without having to download another file
that contains the main method,

also the instructions did say create "a" Java program
so i did so accordingly :>> have a blessed day!
*/
import java.util.Scanner;

public class Queue {
    private int[] queue;      // Array to hold queue elements
    private int front;        // Points to the front of the queue
    private int rear;         // Points to the rear of the queue
    private int size;         // Holds the size of the queue

    // Constructor to initialize the queue
    public Queue(int capacity) {
        queue = new int[capacity];
        front = 0;
        rear = -1;
        size = 0;
    }

    // Method to add an element to the queue (enqueue)
    public void enqueue(int element) {
        if (size == queue.length) {
            System.out.println("Queue is full!");
            return;
        }
        rear = (rear + 1) % queue.length; // Circular increment
        queue[rear] = element;
        size++;
    }

    // Method to remove an element from the queue (dequeue)
    public int dequeue() {
        if (size == 0) {
            System.out.println("Queue is empty!");
            return -1; // Error value (depends on your use case)
        }
        int element = queue[front];
        front = (front + 1) % queue.length; // Circular increment
        size--;
        return element;
    }
    
    // Method to display all elements in the queue
    public void display() {
       if (size == 0) {
           System.out.println("Queue is empty!");
           return;
       }
       System.out.print("Queue elements: ");
       for (int i = 0; i < size; i++) {
           int index = (front + i) % queue.length; // Calculate the circular index
           System.out.print(queue[index] + " ");
       }
       System.out.println();
    }

    public static void main(String[] args) {
        Scanner sc = new Scanner(System.in);
        System.out.print("Please enter the array size: ");
        int arraySize = sc.nextInt();
        Queue queue = new Queue(arraySize); // Create a queue n capacity

        queue.enqueue(10);
        queue.enqueue(20);
        queue.enqueue(30);

        System.out.println("Dequeued: " + queue.dequeue());

        System.out.println("Elements: ");
        queue.display();
    }
}