"""
# Definition for a Node.
class Node:
    def __init__(self, val: Optional[int] = None, children: Optional[List['Node']] = None):
        self.val = val
        self.children = children
"""

class Solution:
    def height(self, root):
        if not root:
            return 0

        m = 0
        for c in root.children:
            m = max(m, self.height(c))
        
        return m + 1

    def maxDepth(self, root: 'Node') -> int:
        return self.height(root)
