#!/usr/bin/env python3
"""
VB Calculator - A simple command-line calculator application.
"""

import sys
from calculator import Calculator
from utils import display_welcome, display_menu, get_number_input, display_result


def main():
    """Main application entry point."""
    display_welcome()
    calc = Calculator()

    while True:
        display_menu()

        try:
            choice = input("\nEnter your choice (0-6): ").strip()

            if choice == '0':
                print("\nThank you for using VB Calculator!")
                print("Goodbye!\n")
                sys.exit(0)

            if choice not in ['1', '2', '3', '4', '5', '6']:
                print("\nError: Invalid choice. Please select 0-6.")
                continue

            num1 = get_number_input("Enter first number: ")
            num2 = get_number_input("Enter second number: ")

            try:
                if choice == '1':
                    result = calc.add(num1, num2)
                    display_result("+", num1, num2, result)
                elif choice == '2':
                    result = calc.subtract(num1, num2)
                    display_result("-", num1, num2, result)
                elif choice == '3':
                    result = calc.multiply(num1, num2)
                    display_result("*", num1, num2, result)
                elif choice == '4':
                    result = calc.divide(num1, num2)
                    display_result("/", num1, num2, result)
                elif choice == '5':
                    result = calc.power(num1, num2)
                    display_result("^", num1, num2, result)
                elif choice == '6':
                    result = calc.modulo(num1, num2)
                    display_result("%", num1, num2, result)
            except ValueError as e:
                print(f"\nError: {e}")

        except (EOFError, KeyboardInterrupt):
            print("\n\nThank you for using VB Calculator!")
            print("Goodbye!\n")
            sys.exit(0)


if __name__ == "__main__":
    main()
