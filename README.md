# Digital Library Management System

A console-based application built in C# (.NET) for managing a digital library's collection of documents — books, magazines, and PDF files.

## Overview

This project implements an object-oriented system to manage documents in a digital library. It supports adding, searching, displaying, and deleting documents, as well as saving and loading the entire collection to and from a file.

## Features

- **Document management**: Add, search (by keyword), display, and remove documents from the library.
- **Multiple document types**: Books, Magazines, and PDF files, each with their own specific properties.
- **Persistence**: Save the library to a CSV-formatted text file and reload it later.
- **Robust error handling**: Custom exceptions and proper handling of file access, format, and missing-document errors.
- **Resource management**: File streams are properly opened and released using `using` blocks.

## Architecture

The project follows core OOP principles — abstraction, inheritance, and polymorphism.

| Class | Description |
|---|---|
| `Document` | Abstract base class defining common properties (`Id`, `Titre`, `Auteur`, `Annee`) and an abstract `AfficherDetails()` method. |
| `Livre` | Represents a book, adds a `NombrePages` property. |
| `Magazine` | Represents a magazine, adds a `Numero` property. |
| `DocumentPDF` | Represents a PDF file, adds a `TailleEnMo` property. |
| `Bibliotheque` | Manages the collection of documents: add, remove, search, display, save, and load. |
| `DocumentNonTrouveException` | Custom exception thrown when a document cannot be found (search or deletion). |
| `Program` | Entry point with a console menu driving all operations. |

## Console Menu

1. Add a document
2. Display all documents
3. Search by keyword
4. Remove a document
5. Save to file
6. Load from file
7. Quit

## Requirements

- .NET 6 or higher
- Visual Studio or JetBrains Rider

## Getting Started

```bash
git clone <repo-url>
cd Exam_pratique
dotnet run
```

## File Format

The library is saved as a plain CSV text file, with each line representing one document and its type-specific data, allowing it to be fully reconstructed on load.
