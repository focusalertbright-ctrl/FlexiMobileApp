using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

public sealed class FormScalerForm
{
    private readonly Form _form;

    // =========================================================
    // ORIGINAL FORM SIZE
    // =========================================================

    private Size _originalFormSize;

    // =========================================================
    // ORIGINAL PANEL INFORMATION
    // =========================================================

    private readonly Dictionary<Control, ControlInfo> _original =
        new Dictionary<Control, ControlInfo>();

    private bool _layoutSaved;
    private bool _resizing;

    // =========================================================
    // CONTROL INFORMATION
    // =========================================================

    private sealed class ControlInfo
    {
        public Rectangle Bounds;
        public Size ParentSize;
    }

    // =========================================================
    // CONSTRUCTOR
    // =========================================================

    public FormScalerForm(Form form)
    {
        if (form == null)
            throw new ArgumentNullException(nameof(form));

        _form = form;

        // We control resizing ourselves.
        _form.AutoScaleMode = AutoScaleMode.None;

        _form.Load += Form_Load;
        _form.Resize += Form_Resize;
    }

    // =========================================================
    // FORM LOAD
    // =========================================================

    private void Form_Load(
        object sender,
        EventArgs e)
    {
        if (_layoutSaved)
            return;

        // ---------------------------------------------------------
        // Save original Designer form size.
        // Example: 1920 x 1080
        // ---------------------------------------------------------

        _originalFormSize =
            _form.ClientSize;

        if (_originalFormSize.Width <= 0 ||
            _originalFormSize.Height <= 0)
        {
            return;
        }

        // ---------------------------------------------------------
        // Save ONLY PANELS.
        // ---------------------------------------------------------

        SavePanels(_form);

        _layoutSaved = true;

        // ---------------------------------------------------------
        // Get monitor.
        // ---------------------------------------------------------

        Screen screen =
            Screen.FromControl(_form);

        Rectangle workingArea =
            screen.WorkingArea;

        // ---------------------------------------------------------
        // Make form fill monitor.
        // ---------------------------------------------------------

        _form.StartPosition =
            FormStartPosition.Manual;

        _form.Location =
            workingArea.Location;

        _form.ClientSize =
            workingArea.Size;

        // ---------------------------------------------------------
        // Resize panels.
        // ---------------------------------------------------------

        ResizePanels();
    }

    // =========================================================
    // SAVE PANELS
    // =========================================================

    private void SavePanels(Control parent)
    {
        foreach (Control control in parent.Controls)
        {
            if (control.IsDisposed)
                continue;

            // -----------------------------------------------------
            // ONLY SAVE PANELS
            // -----------------------------------------------------

            if (control is Panel)
            {
                _original[control] =
                    new ControlInfo
                    {
                        Bounds =
                            control.Bounds,

                        ParentSize =
                            parent.ClientSize
                    };
            }

            // -----------------------------------------------------
            // Search recursively for Panels.
            // -----------------------------------------------------

            if (control.HasChildren)
            {
                SavePanels(control);
            }
        }
    }

    // =========================================================
    // FORM RESIZE
    // =========================================================

    private void Form_Resize(
        object sender,
        EventArgs e)
    {
        if (!_layoutSaved)
            return;

        if (_resizing)
            return;

        ResizePanels();
    }

    // =========================================================
    // RESIZE PANELS
    // =========================================================

    private void ResizePanels()
    {
        if (_resizing)
            return;

        if (_originalFormSize.Width <= 0 ||
            _originalFormSize.Height <= 0)
        {
            return;
        }

        _resizing = true;

        try
        {
            // -----------------------------------------------------
            // Form scale.
            // -----------------------------------------------------

            float scaleX =
                (float)_form.ClientSize.Width /
                _originalFormSize.Width;

            float scaleY =
                (float)_form.ClientSize.Height /
                _originalFormSize.Height;

            // -----------------------------------------------------
            // Resize ONLY panels.
            // -----------------------------------------------------

            foreach (KeyValuePair<Control, ControlInfo> item
                     in _original)
            {
                Control panel =
                    item.Key;

                ControlInfo info =
                    item.Value;

                if (panel.IsDisposed)
                    continue;

                // -------------------------------------------------
                // Make sure parent still exists.
                // -------------------------------------------------

                Control parent =
                    panel.Parent;

                if (parent == null)
                    continue;

                // -------------------------------------------------
                // Calculate scale based on ORIGINAL parent size.
                // -------------------------------------------------

                float parentScaleX =
                    (float)parent.ClientSize.Width /
                    info.ParentSize.Width;

                float parentScaleY =
                    (float)parent.ClientSize.Height /
                    info.ParentSize.Height;

                // -------------------------------------------------
                // Original position.
                // -------------------------------------------------

                int x =
                    (int)Math.Round(
                        info.Bounds.X * parentScaleX);

                int y =
                    (int)Math.Round(
                        info.Bounds.Y * parentScaleY);

                // -------------------------------------------------
                // Original panel size.
                // -------------------------------------------------

                int width =
                    (int)Math.Round(
                        info.Bounds.Width * parentScaleX);

                int height =
                    (int)Math.Round(
                        info.Bounds.Height * parentScaleY);

                // -------------------------------------------------
                // Minimum panel size.
                // -------------------------------------------------

                width =
                    Math.Max(
                        width,
                        10);

                height =
                    Math.Max(
                        height,
                        10);

                // -------------------------------------------------
                // Apply ONLY panel bounds.
                // -------------------------------------------------

                panel.SetBounds(
                    x,
                    y,
                    width,
                    height);

                // =================================================
                // IMPORTANT:
                //
                // DO NOT resize panel.Controls here.
                //
                // Buttons, Labels, TextBoxes, etc. inside the
                // panel keep their original size.
                // =================================================
            }
        }
        finally
        {
            _resizing = false;
        }
    }
}
