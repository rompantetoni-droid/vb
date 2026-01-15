"""
Calculator module providing basic arithmetic operations.
"""


class Calculator:
    """A simple calculator class for basic arithmetic operations."""

    @staticmethod
    def add(a, b):
        """Add two numbers."""
        return a + b

    @staticmethod
    def subtract(a, b):
        """Subtract b from a."""
        return a - b

    @staticmethod
    def multiply(a, b):
        """Multiply two numbers."""
        return a * b

    @staticmethod
    def divide(a, b):
        """Divide a by b."""
        if b == 0:
            raise ValueError("Cannot divide by zero")
        return a / b

    @staticmethod
    def power(a, b):
        """Raise a to the power of b."""
        return a ** b

    @staticmethod
    def modulo(a, b):
        """Return the remainder of a divided by b."""
        if b == 0:
            raise ValueError("Cannot calculate modulo with zero")
        return a % b
