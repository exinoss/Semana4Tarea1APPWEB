// Validaciones personalizadas para formularios SisWood

(function () {
  "use strict";

  // Validar formularios con Bootstrap al enviar
  document.addEventListener("DOMContentLoaded", function () {
    var forms = document.querySelectorAll("form");

    forms.forEach(function (form) {
      form.addEventListener("submit", function (event) {
        if (!form.checkValidity()) {
          event.preventDefault();
          event.stopPropagation();
        }
        form.classList.add("was-validated");
      });
    });

    // Validar campos numéricos para precios
    var precioInputs = document.querySelectorAll(
      'input[type="number"][step="0.01"]',
    );
    precioInputs.forEach(function (input) {
      input.addEventListener("input", function () {
        var value = parseFloat(this.value);
        if (value < 0) {
          this.value = 0;
        }
      });
    });

    // Validar campos de cantidad (enteros positivos)
    var cantidadInputs = document.querySelectorAll(
      'input[name="Cantidad"], input[name="Stock"]',
    );
    cantidadInputs.forEach(function (input) {
      input.addEventListener("input", function () {
        var value = parseInt(this.value);
        if (value < 0 || isNaN(value)) {
          this.value = 0;
        }
      });
    });

    // Formatear RUC/Cédula
    var documentInputs = document.querySelectorAll(
      'input[name="RUC"], input[name="Cedula"]',
    );
    documentInputs.forEach(function (input) {
      input.addEventListener("input", function () {
        this.value = this.value.replace(/[^0-9-]/g, "");
      });
    });

    // Validar teléfono
    var telefonoInputs = document.querySelectorAll('input[name="Telefono"]');
    telefonoInputs.forEach(function (input) {
      input.addEventListener("input", function () {
        this.value = this.value.replace(/[^0-9+\-\s()]/g, "");
      });
    });
  });
})();
