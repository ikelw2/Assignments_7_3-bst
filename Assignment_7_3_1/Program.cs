using System.ComponentModel;
using Spectre.Console;




/// <summary>
/// /////////////  My Solution to Searching BST is in lines 66-81  ///////////////////////////////////////
/// </summary>
/// 

class Program
{
    static void Main(string[] args)
    {
        TreeTools myTreeTools = new();
        TreeNode myTree = new();
        
        
        TreePrinter myTreePrinter = new(); // this function not my own from AI, prints "high speed" in vertical fashion...

        Random random = new();
        // main loop
        do
        {
            // clear each time new array & scores
            Console.Clear();

            // create random tree

            // number of nodes in tree
            int reps = 1; // random.Next(2, 5); //s 8, 15);
            //Console.WriteLine("nodes to add = " + reps);

            // repeat for each node
            while (reps-- > 0)
            {
                //Console.WriteLine("reps = " + reps);

                // digits in random tree
                int r = random.Next(0, 100); // 0-99
                myTree.AddNode(myTree, r);
            }

            Console.Write("PreOrder:    ");
            myTreeTools.walkPreOrder(myTree);
            Console.Write("\nInOrder:   ");
            myTreeTools.WalkInOrder(myTree);
            Console.Write("\nPostOrder: ");
            myTreeTools.WalkPostOrder(myTree);


            //Console.WriteLine();
            //myTreeTools.printAttemptVertical(myTree);
            //Console.WriteLine();
            //Console.SetCursorPosition(30, 0);
            //myTreeTools.printAttemptHorizontal(myTree);
            myTreePrinter.PrintTree(myTree);


            Console.SetCursorPosition(0, 24);
            Console.WriteLine("\n\n\nESC to exit.");
        } while (Console.ReadKey(true).Key != ConsoleKey.Escape);
        //===========================================================

    }
}
///////////////////////////////////////////////////////////////////////
public class TreeTools
{
    public TreeNode RecursiveSearchBST(TreeNode root, int val)
    {
        if (val == root.Val)
            return root;
        if ((val < root.Val) && (root.Left != null))
        { // searchterm is less than root, go left
            return RecursiveSearchBST(root.Left, val);
        }
        else if ((val > root.Val) && (root.Right != null))
        { // searchterm is less than root, go right
            return RecursiveSearchBST(root.Right, val);
        }
        return null;
        // this function designed by me; in retrospect I could have left off the
        // null checks for the left and right nodes, although does save one step
    }

    public TreeNode IterativeSearchBST(TreeNode root, int val) // from class review
    {
        var node = root;
        while (node != null)
        {
            if (val == node.Val)
                return node;

            if (val < node.Val)
                node = node.Left;
            else
                node = node.Right;
        }
        return null; // if null node reached, value is not in tree

        // this function credit to Jeremie. Good work revealing iterative solution
        // for what could have been a relatively inefficient recursive function
    }

    public void walkPreOrder(TreeNode root)
    {
        if (root == null) return;

        Console.Write(root.Val + " ");
        walkPreOrder(root.Left);
        walkPreOrder(root.Right);
    }

    public void WalkInOrder(TreeNode root)
    {
        if (root == null) return;

        WalkInOrder(root.Left);
        Console.Write(root.Val + " ");
        WalkInOrder(root.Right);
    }
    public void WalkPostOrder(TreeNode root)
    {
        if (root == null) return;

        WalkPostOrder(root.Left);
        WalkPostOrder(root.Right);
        Console.Write(root.Val + " ");
    }
    //-------------------------------------------
    public void printAttemptVertical(TreeNode p, int parentXcoord = 50, int level = 6, Direction myDirection = 0)
    {
        if (p != null)
        {
            if (p.Right != null) printAttemptVertical(p.Right, parentXcoord + 3, level + 1, Direction.Right);

            
            if (myDirection == 0)
            {
                Console.SetCursorPosition(parentXcoord, level);
                Console.Write($"*{p.Val,2}");
            }
            if (myDirection == Direction.Right)
            {
                Console.SetCursorPosition(parentXcoord, level);
                //Console.Write("  \\");
                //Console.SetCursorPosition(parentXcoord + 2, level + 1);
                //AnsiConsole.Cursor.MoveDown(1);
                //AnsiConsole.Cursor.MoveRight(1);
                Console.Write($"'{p.Val,2}");
            }
            if (myDirection == Direction.Left)
            {
                Console.SetCursorPosition(parentXcoord, level);
                //Console.Write("/");
                //Console.SetCursorPosition(parentXcoord - 2, level + 1);
                //Console.Write("/");
                //AnsiConsole.Cursor.MoveDown(1);
                //AnsiConsole.Cursor.MoveLeft(1);
                Console.Write($"{p.Val,2}'");
            }

            // print left node
            if (p.Left != null) printAttemptVertical(p.Left, parentXcoord - 3, level + 1, Direction.Left);

        }
    }
    //-------------------------------------------
    public void printAttemptHorizontal(TreeNode p, int indent = 0, Direction direction = Direction.Root)
    {
        if (p != null)
        {
            if (p.Right != null) printAttemptHorizontal(p.Right, indent + 4, Direction.Right);

            // print node
            string dir = string.Empty;
            if (direction == Direction.Root)
                dir = "*";
            if (direction == Direction.Right)
                dir = "/";
            if (direction == Direction.Left)
                dir = "\\";
            string buf = " ".PadLeft(indent, ' ');
            Console.WriteLine($"{buf}{dir}{p.Val}");

            // print left node
            if (p.Left != null) printAttemptHorizontal(p.Left, indent + 4, Direction.Left);

        }
    }
}

public enum Direction
{
    Root, Left, Right
}
///////////////////////////////////////////////////////////////////////
public class TreeNode
{
    public int Val { get; set; }
    public TreeNode Left { get; set; }
    public TreeNode Right { get; set; }
    public TreeNode Parent { get; set; }
    public int NodeCount { get; set; }

    public int Column { get; set; } // for cool printing function below
    public int Row { get; set; }// for cool printing function below
    public TreeNode(int val = 0, TreeNode left = null, TreeNode right = null)
    { // used for creating new treenode root
        Val = val;
        Left = left;
        Right = right;
        NodeCount = 0;
    }
    //-------------------------------------------
    public TreeNode AddNode(TreeNode root, int val)
    { // used for adding new leafs/nodes/etc

        // if tree is empty, create root
        if (root.Val == 0 && root.Left == null && root.Right == null)
        {
            root.Val = val;
            //Console.WriteLine("AddNode " + val + " (as root)");
            NodeCount++;
            return root;
        }

        // node is not empty, walk to available branch... 

        var node = root;
        TreeNode parent = null;
        bool nodeIsLeft = false;

        while (node != null) // find opening by iteratively traversing down tree in standard order...
        {
            if (val == node.Val)
            {// if duplicate
                //Console.WriteLine("dup:" + node.Val + ", " + val + ". no new node added");
                return node;
            }

            // not duplicate, proceed with finding another node or null branch

            parent = node; // iteratively traverse down tree to find opening... 

            if (val < node.Val)
            {
                nodeIsLeft = true;
                node = node.Left;
            }
            else
            {
                nodeIsLeft = false;
                node = node.Right;
            }

        }
        //Console.WriteLine("AddNode " + val);
        TreeNode newNode = new(val);
        if (nodeIsLeft)
        {
            parent.Left = newNode;
        }
        else
        {
            parent.Right = newNode;
        }
        NodeCount++;
        return newNode;

    }
    //-------------------------------------------
}

// ///////////////////////////////////////////////////////
// /////////////////////////////////////////////////////////
// /////////////////////////////////////////////////////////// below is not my code,
// just entered it from google to view cool visual of bst, and how to implement it
// I added some adjustments to make it better looking from UI perspective


public class TreePrinter
{
    private int _currentColumn = 0;
    private int ColumnMultiplier = 3; // Spacing scale

    // 1. Assign Grid Coordinates
    public void AssignCoordinates(TreeNode root)
    {
        _currentColumn = 0;
        CalculateCoordinates(root, 0);
    }

    //private void CalculateCoordinates(TreeNode node, int currentDepth)
    //{
    //    if (node == null) return;

    //    CalculateCoordinates(node.Left, currentDepth + 1);

    //    node.Row = currentDepth;
    //    node.Column = _currentColumn;
    //    _currentColumn++; // Move to next horizontal column

    //    CalculateCoordinates(node.Right, currentDepth + 1);
    //}

    //// 2. Print Line-by-Line using Coordinates
    //public void PrintTree(TreeNode root)
    //{
    //    if (root == null) return;

    //    // Assign coordinates first
    //    AssignCoordinates(root);

    //    // Standard BFS queue for level-by-level processing
    //    Queue<TreeNode> queue = new Queue<TreeNode>();
    //    queue.Enqueue(root);

    //    int currentLine = 0;
    //    int columnWidthMultiplier = 4; // Space out columns (4 characters per column slot)

    //    while (queue.Count > 0)
    //    {
    //        int levelSize = queue.Count;

    //        for (int i = 0; i < levelSize; i++)
    //        {
    //            TreeNode node = queue.Dequeue();

    //            // Calculate screen X position based on assigned column index
    //            int screenX = node.Column * columnWidthMultiplier;

    //            // Position the console cursor dynamically
    //            Console.SetCursorPosition(screenX, node.Row);
    //            Console.Write(node.Val);

    //            // Enqueue children for the next line
    //            if (node.Left != null) queue.Enqueue(node.Left);
    //            if (node.Right != null) queue.Enqueue(node.Right);
    //        }

    //        currentLine++;
    //        Console.WriteLine(); // Move down to setup for the next row
    //    }

    //    // Push final console prompt below the printed tree
    //    Console.SetCursorPosition(0, currentLine + 2);
    //}


    public void PrintTree(TreeNode root)
    {
        if (root == null) return;

        // 1. Assign coordinates to every node
        _currentColumn = 0;
        int startingRow = 3;
        CalculateCoordinates(root, 0);

        // 2. Setup level-by-level traversal
        //Queue<TreeNode> queue = new Queue<TreeNode>();
        //queue.Enqueue(root);
        Queue<(TreeNode Node, Direction Relation)> queue = new Queue<(TreeNode, Direction)>();
        queue.Enqueue((root, Direction.Root));

        AnsiConsole.Cursor.Hide();

        int maxRowReached = 0;

        while (queue.Count > 0)
        {
            int levelSize = queue.Count;

            for (int i = 0; i < levelSize; i++)
            {
                //TreeNode node = queue.Dequeue();
                //maxRowReached = Math.Max(maxRowReached, node.Row);
                var currentItem = queue.Dequeue();
                TreeNode node = currentItem.Node;
                Direction relation = currentItem.Relation;

                // Calculate the actual screen row location (doubled to make room for branch lines)
                int screenRow = (node.Row * 2) + startingRow;
                int parentX = node.Column * ColumnMultiplier;

                if (parentX > 115)
                {
                    Console.Clear();
                    Console.WriteLine("Too large");
                    ColumnMultiplier--;
                    return;
                }
                
                // Print the Node Value
                //Console.SetCursorPosition(parentX, screenRow);
                //AnsiConsole.Markup($"[red]{node.Val}[/]");

                // Print the Node Value
                string color = "red";
                if (relation == Direction.Left)
                    color = "green";
                if (relation == Direction.Right)
                    color = "yellow";
                Console.SetCursorPosition(parentX, screenRow);
                AnsiConsole.Markup($"[{color}]{node.Val}[/]");

                // Draw Left Branch
                if (node.Left != null)
                {
                    int childX = node.Left.Column * ColumnMultiplier;
                    // Find the character column exactly halfway between parent and child
                    int branchX = childX + (parentX - childX) / 2;

                    Console.SetCursorPosition(branchX, screenRow + 1);
                    AnsiConsole.Markup("[green]/[/]");
                    queue.Enqueue((node.Left, Direction.Left));
                }

                // Draw Right Branch
                if (node.Right != null)
                {
                    int childX = node.Right.Column * ColumnMultiplier;
                    // Find the character column exactly halfway between parent and child
                    int branchX = parentX + (childX - parentX) / 2;

                    Console.SetCursorPosition(branchX, screenRow + 1);
                    AnsiConsole.Markup("[yellow]\\[/]");
                    queue.Enqueue((node.Right, Direction.Right));
                }
            }
        }

        // Place cursor safely below the printed tree
        Console.SetCursorPosition(0, (maxRowReached * 2) + 3);
        AnsiConsole.Cursor.Show();
    }

    private void CalculateCoordinates(TreeNode node, int currentDepth)
    {
        if (node == null) return;

        CalculateCoordinates(node.Left, currentDepth + 1);

        node.Row = currentDepth;
        node.Column = _currentColumn;
        _currentColumn++;

        CalculateCoordinates(node.Right, currentDepth + 1);
    }

}
