// Gestión de productos en formularios de Compras
document.addEventListener('DOMContentLoaded', function() {
    const productosBody = document.getElementById('productosBody');
    const addBtn = document.getElementById('addProducto');
    
    if (!productosBody || !addBtn) return;
    
    let rowIndex = productosBody.querySelectorAll('.producto-row').length;
    
    // Obtener opciones de productos del primer select
    const firstSelect = productosBody.querySelector('.producto-select');
    if (!firstSelect) return;
    
    const productosOptions = Array.from(firstSelect.options)
        .filter(opt => opt.value)
        .map(opt => `<option value="${opt.value}" data-precio="${opt.dataset.precio}">${opt.text}</option>`)
        .join('');
    
    addBtn.addEventListener('click', function() {
        const newRow = document.createElement('tr');
        newRow.className = 'producto-row';
        newRow.dataset.index = rowIndex;
        newRow.innerHTML = `
            <td>
                <select name="DetalleCompras[${rowIndex}].ProductoId" class="form-select producto-select" required>
                    <option value="">-- Seleccione --</option>
                    ${productosOptions}
                </select>
            </td>
            <td>
                <input type="number" name="DetalleCompras[${rowIndex}].Cantidad" class="form-control cantidad-input" value="1" min="1" required />
            </td>
            <td>
                <div class="input-group">
                    <span class="input-group-text">$</span>
                    <input type="number" name="DetalleCompras[${rowIndex}].PrecioUnitario" class="form-control precio-input" step="0.01" min="0.01" required />
                </div>
            </td>
            <td>
                <div class="input-group">
                    <span class="input-group-text">$</span>
                    <input type="text" class="form-control subtotal-display" readonly />
                </div>
            </td>
            <td>
                <button type="button" class="btn btn-outline-danger btn-sm remove-row" title="Eliminar">
                    <i class="bi bi-trash"></i>
                </button>
            </td>
        `;
        productosBody.appendChild(newRow);
        rowIndex++;
        attachEventHandlers(newRow);
    });
    
    function attachEventHandlers(row) {
        const select = row.querySelector('.producto-select');
        const cantidadInput = row.querySelector('.cantidad-input');
        const precioInput = row.querySelector('.precio-input');
        
        if (select) {
            select.addEventListener('change', function() {
                const option = this.options[this.selectedIndex];
                const precio = option.dataset.precio || 0;
                precioInput.value = parseFloat(precio).toFixed(2);
                calculateSubtotal(row);
            });
        }
        
        if (cantidadInput) {
            cantidadInput.addEventListener('input', () => calculateSubtotal(row));
        }
        
        if (precioInput) {
            precioInput.addEventListener('input', () => calculateSubtotal(row));
        }
        
        const removeBtn = row.querySelector('.remove-row');
        if (removeBtn) {
            removeBtn.addEventListener('click', function() {
                if (productosBody.querySelectorAll('.producto-row').length > 1) {
                    row.remove();
                    calculateTotal();
                }
            });
        }
    }
    
    function calculateSubtotal(row) {
        const cantidad = parseFloat(row.querySelector('.cantidad-input').value) || 0;
        const precio = parseFloat(row.querySelector('.precio-input').value) || 0;
        const subtotal = cantidad * precio;
        row.querySelector('.subtotal-display').value = subtotal.toFixed(2);
        calculateTotal();
    }
    
    function calculateTotal() {
        let total = 0;
        document.querySelectorAll('.subtotal-display').forEach(input => {
            total += parseFloat(input.value) || 0;
        });
        const totalDisplay = document.getElementById('totalDisplay');
        const totalHidden = document.getElementById('totalHidden');
        if (totalDisplay) totalDisplay.value = total.toFixed(2);
        if (totalHidden) totalHidden.value = total.toFixed(2);
    }
    
    // Attach handlers to all existing rows
    productosBody.querySelectorAll('.producto-row').forEach(row => {
        attachEventHandlers(row);
    });
});
