# Linked List Addition (C#)

This project adds two numbers represented using linked lists.

Each input number is stored in forward order (example: `1 -> 2 -> 3` represents 123).
To perform addition, the lists are reversed into strings, converted into numbers, added,
and the result is stored back into a new linked list.

## Example

Input:
- List 1: `1 -> 2 -> 3`  (123)
- List 2: `4 -> 5 -> 6`  (456)

Process:
- Reverse List 1 → 321
- Reverse List 2 → 654
- Add → 975
- Result list created from "975" → `9 -> 7 -> 5`

Output:
- Result: `9 -> 7 -> 5` (represents 579 in reverse order)

## What I learned
- Linked list traversal
- Recursion for reversing
- Building a linked list from computed output
- Handling carry logic indirectly using numeric conversion

## Tech
- C#
- Visual Studio / .NET
