/*
// Definition for a Node.
public class Node {
    public int val;
    public IList<Node> children;

    public Node() {}

    public Node(int _val) {
        val = _val;
    }

    public Node(int _val, IList<Node> _children) {
        val = _val;
        children = _children;
    }
}
*/

public class Solution {
    private int height(Node root){
        if(root == null){
            return(0);
        }
        
        int max = 0;
        for(int i = 0; i < root.children.Count; i++){
            max = Math.Max(max, height(root.children[i]));
        }

        return(max + 1);
    }

    public int MaxDepth(Node root) {
        return(height(root));
    }
}
