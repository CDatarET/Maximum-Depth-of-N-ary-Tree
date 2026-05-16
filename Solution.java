/*
// Definition for a Node.
class Node {
    public int val;
    public List<Node> children;

    public Node() {}

    public Node(int _val) {
        val = _val;
    }

    public Node(int _val, List<Node> _children) {
        val = _val;
        children = _children;
    }
};
*/

class Solution {
    private int height(Node root){
        if(root == null){
            return(0);
        }
        
        int max = 0;
        for(int i = 0; i < root.children.size(); i++){
            max = Math.max(max, height(root.children.get(i)));
        }

        return(max + 1);
    }

    public int maxDepth(Node root) {
        return(height(root));
    }
}
