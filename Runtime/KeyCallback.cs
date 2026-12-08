using System;
using Nox.CCK.Utils;
using UnityEngine.InputSystem;

namespace Nox.KeyBinding.Runtime {
	public class KeyCallback {
		public KeyCallback(int id, Action<object> callback) {
			Id       = id;
			Callback = callback;
		}

		public readonly   int            Id;
		internal readonly Action<object> Callback;

		/// <summary>
		/// A key typed into a field of the UI belongs to the field, not to the bindings (Tab toggles the menu,
		/// W walks). The release always goes through, so a key held when the focus was taken falls back to zero.
		/// </summary>
		public void OnPerformed(InputAction.CallbackContext context)
			=> Invoke(context);

		public void OnCanceled(InputAction.CallbackContext context)
			=> Callback?.Invoke(context.ReadValueAsObject());

		public void OnStarted(InputAction.CallbackContext context)
			=> Invoke(context);

		private void Invoke(InputAction.CallbackContext context) {
			if (UiKeyboardFocus.Typing)
				return;

			Callback?.Invoke(context.ReadValueAsObject());
		}

		public override string ToString()
			=> $"{GetType().Name}[Callback={Callback?.Method.Name ?? "null"}]";
	}
}
