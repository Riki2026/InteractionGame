using Godot;
using Microsoft.VisualBasic;
using System;
using System.Diagnostics;

public interface IInteractable
{
	bool IsInteractedWith { get; set; }
	void Interact();
	void Release();
}
