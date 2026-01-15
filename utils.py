"""
Utility functions for the application.
"""

import sys


def get_number_input(prompt):
    """Get a number from user input with error handling."""
    while True:
        try:
            value = input(prompt)
            return float(value)
        except ValueError:
            print("Error: Please enter a valid number.")
        except (EOFError, KeyboardInterrupt):
            print("\nExiting...")
            sys.exit(0)


def display_menu():
    """Display the calculator menu."""
    print("\n" + "=" * 40)
    print("Calculator Menu")
    print("=" * 40)
    print("1. Addition (+)")
    print("2. Subtraction (-)")
    print("3. Multiplication (*)")
    print("4. Division (/)")
    print("5. Power (^)")
    print("6. Modulo (%)")
    print("0. Exit")
    print("=" * 40)


def display_welcome():
    """Display welcome message."""
    print("\n" + "*" * 40)
    print("Welcome to the VB Calculator!")
    print("*" * 40)
    print("\nA simple command-line calculator")
    print("for basic arithmetic operations.")


def display_result(operation, num1, num2, result):
    """Display the calculation result."""
    print(f"\nResult: {num1} {operation} {num2} = {result}")
