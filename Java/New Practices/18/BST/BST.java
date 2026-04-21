/*
GROUP 6 Leader: Injug, Anakin

Baclohan
Cortes
Bagonggong
Tamayo
Atamosa
Necessario

BST Class with methods:

insert
insertRec

search
searchRec

delete
deleteRec

findMin

inorder
inorderRec

postorder
postorderRec

levelOrder

displayTree

printTree
*/

import java.util.LinkedList;
import java.util.Queue;

public class BST {
    Node root;

    public void insert(int value) {
        root = insertRec(root, value);
    }

    private Node insertRec(Node node, int value) {
        if (node == null) return new Node(value);
        if (value < node.data) node.left = insertRec(node.left, value);
        else if (value > node.data) node.right = insertRec(node.right, value);
        return node;
    }

    public boolean search(int value) {
        return searchRec(root, value);
    }

    private boolean searchRec(Node node, int value) {
        if (node == null) return false;
        if (value == node.data) return true;
        if (value < node.data) return searchRec(node.left, value);
        else return searchRec(node.right, value);
    }

    public void delete(int value) {
        root = deleteRec(root, value);
    }

    private Node deleteRec(Node node, int value) {
        if (node == null) return null;
        if (value < node.data) node.left = deleteRec(node.left, value);
        else if (value > node.data) node.right = deleteRec(node.right, value);
        else {
            if (node.left == null && node.right == null) return null;
            if (node.left == null) return node.right;
            if (node.right == null) return node.left;
            Node minNode = findMin(node.right);
            node.data = minNode.data;
            node.right = deleteRec(node.right, minNode.data);
        }
        return node;
    }

    private Node findMin(Node node) {
        while (node.left != null) node = node.left;
        return node;
    }

    public void inorder() {
        inorderRec(root);
        System.out.println();
    }

    private void inorderRec(Node node) {
        if (node != null) {
            inorderRec(node.left);
            System.out.print(node.data + " ");
            inorderRec(node.right);
        }
    }

    public void postorder() {
        postorderRec(root);
        System.out.println();
    }

    private void postorderRec(Node node) {
        if (node != null) {
            postorderRec(node.left);
            postorderRec(node.right);
            System.out.print(node.data + " ");
        }
    }

    public void levelOrder() {
        if (root == null) return;
        Queue<Node> queue = new LinkedList<Node>();
        queue.add(root);
        while (!queue.isEmpty()) {
            Node current = queue.remove();
            System.out.print(current.data + " ");
            if (current.left != null) queue.add(current.left);
            if (current.right != null) queue.add(current.right);
        }
        System.out.println();
    }

       public void displayTree() {
        System.out.println("\nTree Structure:");
        printTree(root, 0);
    }

    private void printTree(Node node, int level) {
        if (node == null) return;

        printTree(node.right, level + 1); 

        for (int i = 0; i < level; i++) {
            System.out.print("   ");
        }
        System.out.println(node.data);

        printTree(node.left, level + 1); 
        }
}