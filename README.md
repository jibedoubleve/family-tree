# Family Tree

A small POC to play with **recursive CTEs** (SQL) and the WPF **TreeView**.

An in-memory SQLite database holds a table of people, each one pointing to its parent. A recursive CTE walks this hierarchy, and the result is shown as a family tree in a TreeView.

> **Note:** using a CTE to fetch the *whole* hierarchy is overkill. A plain `SELECT * FROM person` and rebuilding the tree in code (e.g. with an `id → node` dictionary) is simpler. A recursive CTE becomes worthwhile when you only need *part* of the hierarchy: the descendants or ancestors of one person, or a limited depth.

Stack: .NET / WPF, SQLite, Dapper, CommunityToolkit.Mvvm.

<sub>Only this README was written with AI.</sub>
