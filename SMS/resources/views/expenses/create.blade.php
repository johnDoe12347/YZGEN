@extends('layouts.app')

@section('content')

<div class="container-fluid">

    <div class="row justify-content-start">

        @include('layouts.left-menu')

        <div class="col-xs-12 col-sm-12 col-md-12 col-lg-10 col-xl-10 col-xxl-10">

            <div class="row pt-4">

                <div class="col mt-3">

                    @include('session-messages')

                    <div class="card shadow-sm">

                        {{-- ===================================================== --}}
                        {{-- CARD HEADER --}}
                        {{-- ===================================================== --}}

                        <div class="card-header">

                            <p class="fw-bold mb-0" style="font-size:20px">
                                Create Expense
                            </p>

                        </div>


                        {{-- ===================================================== --}}
                        {{-- CARD BODY --}}
                        {{-- ===================================================== --}}

                        <div class="card-body">

                            <form action="{{ route('expenses.store') }}" method="POST" enctype="multipart/form-data"
                                id="expenseForm">

                                @csrf


                                {{-- ================================================= --}}
                                {{-- EXPENSE HEADER NAME --}}
                                {{-- ================================================= --}}

                                <div class="mb-3">

                                    <label class="form-label">

                                        Expense Name

                                        <span class="text-danger">*</span>

                                    </label>

                                    <input type="text" name="expense_header_name" class="form-control"
                                        placeholder="e.g. September Office Expenses"
                                        value="{{ old('expense_header_name') }}" required>

                                    @error('expense_header_name')
                                    <div class="text-danger small mt-1">
                                        {{ $message }}
                                    </div>
                                    @enderror

                                </div>


                                {{-- ================================================= --}}
                                {{-- DESCRIPTION --}}
                                {{-- ================================================= --}}

                                <div class="mb-3">

                                    <label class="form-label">
                                        Description
                                    </label>

                                    <textarea name="expense_header_description" class="form-control" rows="3"
                                        placeholder="Enter expense description...">{{ old('expense_header_description') }}</textarea>

                                    @error('expense_header_description')
                                    <div class="text-danger small mt-1">
                                        {{ $message }}
                                    </div>
                                    @enderror

                                </div>


                                {{-- ================================================= --}}
                                {{-- EXPENSE DATE --}}
                                {{-- ================================================= --}}

                                <div class="mb-3">

                                    <label class="form-label">

                                        Expense Date

                                        <span class="text-danger">*</span>

                                    </label>

                                    <input type="text" name="expensed_at" id="expensedAt" class="form-control"
                                        placeholder="dd/mm/yyyy" value="{{ old('expensed_at') }}" autocomplete="off"
                                        required>

                                    @error('expensed_at')
                                    <div class="text-danger small mt-1">
                                        {{ $message }}
                                    </div>
                                    @enderror

                                </div>


                                {{-- ================================================= --}}
                                {{-- NOTES --}}
                                {{-- ================================================= --}}

                                <div class="mb-4">

                                    <label class="form-label">
                                        Notes
                                    </label>

                                    <textarea name="notes" rows="3" class="form-control"
                                        placeholder="Any notes or remarks...">{{ old('notes') }}</textarea>

                                    @error('notes')
                                    <div class="text-danger small mt-1">
                                        {{ $message }}
                                    </div>
                                    @enderror

                                </div>


                                {{-- ================================================= --}}
                                {{-- EXPENSE ITEMS --}}
                                {{-- ================================================= --}}

                                <div class="mb-4">

                                    <label class="form-label fw-bold">
                                        Expense Items
                                    </label>

                                    <div class="table-responsive">

                                        <table class="table table-bordered table-hover align-middle text-center"
                                            id="itemsTable">

                                            <thead class="table-light fw-semibold">

                                                <tr>

                                                    <th style="min-width:220px">
                                                        Expense Type
                                                    </th>

                                                    <th style="min-width:120px">
                                                        Count
                                                    </th>

                                                    <th style="min-width:160px">
                                                        Cost Amount
                                                    </th>


                                                    <th style="min-width:220px">
                                                        Notes
                                                    </th>

                                                    <th style="min-width:230px">
                                                        Actions
                                                    </th>

                                                </tr>

                                            </thead>


                                            <tbody id="itemsTableBody">


                                                {{-- ================================================= --}}
                                                {{-- FIRST ITEM --}}
                                                {{-- ================================================= --}}

                                                <tr data-index="0">

                                                    {{-- EXPENSE TYPE --}}
                                                    <td>

                                                        <select name="items[0][expense_type_id]" class="form-select"
                                                            required>

                                                            <option value="" disabled selected>

                                                                Select Expense Type

                                                            </option>

                                                            @foreach ($expense_types as $expense_type)

                                                            <option value="{{ $expense_type->id }}"
                                                                {{ old('items.0.expense_type_id') == $expense_type->id ? 'selected' : '' }}>

                                                                {{ $expense_type->expense_type_name }}

                                                            </option>

                                                            @endforeach

                                                        </select>

                                                    </td>

                                                    {{-- COUNT --}}
                                                    <td>

                                                        <input type="number" name="items[0][count]" class="form-control"
                                                            min="1" placeholder="Count">

                                                    </td>


                                                    {{-- COST --}}
                                                    <td>

                                                        <input type="number" name="items[0][expense_cost_amount]"
                                                            class="form-control expense-cost" min="0" step="0.01"
                                                            placeholder="0.00" required>

                                                    </td>

                                                    {{-- NOTES --}}
                                                    <td>

                                                        <textarea name="items[0][notes]" class="form-control" rows="1"
                                                            placeholder="Item notes"></textarea>

                                                    </td>


                                                    {{-- ACTIONS --}}
                                                    <td>

                                                        <div class="d-flex justify-content-center gap-1 flex-wrap">

                                                            {{-- DELETE --}}
                                                            <button type="button"
                                                                class="btn btn-danger btn-sm deleteRowBtn">

                                                                <i class="fa-solid fa-trash me-1"></i>

                                                                Delete

                                                            </button>


                                                            {{-- ADD RECEIVE --}}
                                                            <button type="button"
                                                                class="btn btn-outline-primary btn-sm addReceiveBtn"
                                                                data-index="0" data-bs-toggle="modal"
                                                                data-bs-target="#receiveModal">

                                                                <i class="fa-solid fa-paperclip me-1"></i>

                                                                Add Receive

                                                            </button>


                                                            {{-- VIEW RECEIVE --}}
                                                            <button type="button"
                                                                class="btn btn-secondary btn-sm viewReceiveBtn d-none"
                                                                data-index="0" data-bs-toggle="modal"
                                                                data-bs-target="#viewReceiveModal">

                                                                <i class="fa-solid fa-eye me-1"></i>

                                                                View

                                                            </button>

                                                        </div>

                                                    </td>

                                                </tr>

                                            </tbody>

                                        </table>

                                    </div>


                                    {{-- ================================================= --}}
                                    {{-- TOTAL --}}
                                    {{-- ================================================= --}}

                                    <div class="row justify-content-end mt-3">

                                        <div class="col-md-4">

                                            <div class="input-group">

                                                <span class="input-group-text fw-bold">
                                                    Total
                                                </span>

                                                <input type="text" id="totalExpense"
                                                    class="form-control text-end fw-bold" value="0.00" readonly>

                                            </div>

                                        </div>

                                    </div>


                                    {{-- ================================================= --}}
                                    {{-- FORM BUTTONS --}}
                                    {{-- ================================================= --}}

                                    <div class="d-flex justify-content-start flex-wrap mt-3">

                                        {{-- ADD ITEM --}}
                                        <button type="button" class="btn btn-outline-primary mt-2" id="addRowBtn">

                                            <i class="fa-solid fa-plus me-1"></i>

                                            Add Item

                                        </button>


                                        {{-- CREATE --}}
                                        <button type="submit" class="btn btn-outline-primary mt-2 ms-2">

                                            <i class="fa-solid fa-check me-1"></i>

                                            Create Expense

                                        </button>


                                        {{-- CANCEL --}}
                                        <a href="{{ route('expenses.index') }}"
                                            class="btn btn-outline-danger mt-2 ms-2">

                                            <i class="fa-solid fa-xmark me-1"></i>

                                            Cancel

                                        </a>

                                    </div>

                                </div>

                            </form>

                        </div>

                    </div>

                </div>

            </div>

        </div>

    </div>

</div>



{{-- =============================================================== --}}
{{-- ADD RECEIVE MODAL --}}
{{-- =============================================================== --}}

<div class="modal fade" id="receiveModal" tabindex="-1" aria-labelledby="receiveModalLabel" aria-hidden="true">

    <div class="modal-dialog modal-dialog-centered">

        <div class="modal-content">

            {{-- HEADER --}}
            <div class="modal-header">

                <h5 class="modal-title" id="receiveModalLabel">

                    <i class="fa-solid fa-paperclip me-2"></i>

                    Add Receive

                </h5>

                <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close">
                </button>

            </div>


            {{-- BODY --}}
            <div class="modal-body">

                <div class="mb-3">

                    <label class="form-label fw-semibold">

                        Attach Expense File

                        <span class="text-danger">*</span>

                    </label>

                    <input type="file" id="receiveFileInput" class="form-control"
                        accept=".pdf,.doc,.docx,.xls,.xlsx,.jpg,.jpeg,.png">

                    <small class="text-muted">

                        PDF, Word, Excel, JPG and PNG files are allowed.

                        Maximum 10MB.

                    </small>

                </div>

            </div>


            {{-- FOOTER --}}
            <div class="modal-footer">

                <button type="button" class="btn btn-outline-secondary" data-bs-dismiss="modal">

                    Cancel

                </button>

                <button type="button" class="btn btn-primary" id="saveReceiveBtn">

                    <i class="fa-solid fa-check me-1"></i>

                    Add Receive

                </button>

            </div>

        </div>

    </div>

</div>



{{-- =============================================================== --}}
{{-- VIEW RECEIVE MODAL --}}
{{-- =============================================================== --}}

<div class="modal fade" id="viewReceiveModal" tabindex="-1" aria-labelledby="viewReceiveModalLabel" aria-hidden="true">

    <div class="modal-dialog modal-xl modal-dialog-centered">

        <div class="modal-content">

            <div class="modal-header">

                <h5 class="modal-title" id="viewReceiveModalLabel">

                    <i class="fa-solid fa-file me-2"></i>

                    View Receive File

                </h5>

                <button type="button" class="btn-close" data-bs-dismiss="modal">
                </button>

            </div>


            <div class="modal-body">

                <div id="receiveFileInfo" class="alert alert-light" style="display:none;">

                    <strong>File:</strong>

                    <span id="receiveFileName"></span>

                </div>


                {{-- PDF --}}
                <iframe id="receivePdfPreview" style="
                        width:100%;
                        height:600px;
                        display:none;
                        border:1px solid #ddd;
                    ">
                </iframe>


                {{-- IMAGE --}}
                <div class="text-center" id="receiveImageContainer">

                    <img id="receiveImagePreview" src="" alt="Receive File" style="
                            max-width:100%;
                            max-height:600px;
                            display:none;
                        ">

                </div>


                {{-- OTHER FILE --}}
                <div id="receiveOtherPreview" class="text-center" style="display:none;">

                    <i class="fa-solid fa-file fa-4x text-secondary mb-3">
                    </i>

                    <div>

                        <strong id="receiveOtherFileName"></strong>

                    </div>

                    <a href="#" id="receiveDownloadLink" class="btn btn-primary mt-3" download>

                        <i class="fa-solid fa-download me-1"></i>

                        Download File

                    </a>

                </div>


                {{-- NO FILE --}}
                <div id="receiveNoFile" class="text-center text-muted" style="display:none;">

                    No receive file available.

                </div>

            </div>

        </div>

    </div>

</div>



{{-- =============================================================== --}}
{{-- JAVASCRIPT --}}
{{-- =============================================================== --}}

<script>
$(document).ready(function() {

    // =============================================================
    // EXPENSE TYPES
    // =============================================================

    const expenseTypeOptions = `
        @foreach ($expense_types as $expense_type)

            <option value="{{ $expense_type->id }}">
                {{ $expense_type->expense_type_name }}
            </option>

        @endforeach
    `;


    // =============================================================
    // ITEM INDEX
    // =============================================================

    let itemIndex = 1;


    // =============================================================
    // CURRENT RECEIVE INDEX
    // =============================================================

    let currentReceiveIndex = null;


    // =============================================================
    // INITIAL DATE PICKER
    // =============================================================

    flatpickr('#expensedAt', {
        enableTime: false,
        dateFormat: "d/m/Y",
        allowInput: true
    });


    // =============================================================
    // ADD NEW ITEM
    // =============================================================

    $('#addRowBtn').on('click', function() {

        const row = `

            <tr data-index="${itemIndex}">

                <td>

                    <select
                        name="items[${itemIndex}][expense_type_id]"
                        class="form-select"
                        required>

                        <option
                            value=""
                            disabled
                            selected>

                            Select Expense Type

                        </option>

                        ${expenseTypeOptions}

                    </select>

                </td>


                <td>

                    <input
                        type="number"
                        name="items[${itemIndex}][expense_cost_amount]"
                        class="form-control expense-cost"
                        min="0"
                        step="0.01"
                        placeholder="0.00"
                        required>

                </td>


                <td>

                    <input
                        type="number"
                        name="items[${itemIndex}][count]"
                        class="form-control"
                        min="1"
                        placeholder="Count">

                </td>


                <td>

                    <textarea
                        name="items[${itemIndex}][notes]"
                        class="form-control"
                        rows="1"
                        placeholder="Item notes"></textarea>

                </td>


                <td>

                    <div
                        class="d-flex justify-content-center gap-1 flex-wrap">

                        <button
                            type="button"
                            class="btn btn-danger btn-sm deleteRowBtn">

                            <i class="fa-solid fa-trash me-1"></i>

                            Delete

                        </button>


                        <button
                            type="button"
                            class="btn btn-outline-primary btn-sm addReceiveBtn"
                            data-index="${itemIndex}"
                            data-bs-toggle="modal"
                            data-bs-target="#receiveModal">

                            <i class="fa-solid fa-paperclip me-1"></i>

                            Add Receive

                        </button>


                        <button
                            type="button"
                            class="btn btn-secondary btn-sm viewReceiveBtn d-none"
                            data-index="${itemIndex}"
                            data-bs-toggle="modal"
                            data-bs-target="#viewReceiveModal">

                            <i class="fa-solid fa-eye me-1"></i>

                            View

                        </button>

                    </div>

                </td>

            </tr>

        `;


        $('#itemsTableBody').append(row);

        itemIndex++;

    });


    // =============================================================
    // DELETE ITEM
    // =============================================================

    $(document).on(
        'click',
        '.deleteRowBtn',
        function() {

            const rows =
                $('#itemsTableBody tr');


            if (rows.length <= 1) {

                alert(
                    'At least one expense item is required.'
                );

                return;

            }


            $(this)
                .closest('tr')
                .remove();


            calculateTotal();

        }
    );


    // =============================================================
    // CALCULATE TOTAL
    // =============================================================

    function calculateTotal() {

        let total = 0;


        $('.expense-cost').each(function() {

            const value =
                parseFloat($(this).val()) || 0;

            total += value;

        });


        $('#totalExpense')
            .val(total.toFixed(2));

    }


    // =============================================================
    // COST CHANGE
    // =============================================================

    $(document).on(
        'input',
        '.expense-cost',
        function() {

            calculateTotal();

        }
    );


    // =============================================================
    // OPEN RECEIVE MODAL
    // =============================================================

    $(document).on(
        'click',
        '.addReceiveBtn',
        function() {

            currentReceiveIndex =
                $(this).data('index');


            $('#receiveFileInput').val('');

        }
    );


    // =============================================================
    // SAVE RECEIVE
    // =============================================================

    $('#saveReceiveBtn').on(
        'click',
        function() {

            if (
                currentReceiveIndex === null ||
                currentReceiveIndex === undefined
            ) {

                alert(
                    'Unable to determine expense row.'
                );

                return;

            }


            const fileInput =
                $('#receiveFileInput')[0];


            if (!fileInput.files.length) {

                alert(
                    'Please select a receive file.'
                );

                return;

            }


            const file =
                fileInput.files[0];


            // Maximum 10MB

            const maxSize =
                10 * 1024 * 1024;


            if (file.size > maxSize) {

                alert(
                    'File size must not exceed 10MB.'
                );

                return;

            }


            // =====================================================
            // CREATE HIDDEN FILE INPUT
            // =====================================================

            const newFileInput =
                document.createElement('input');


            newFileInput.type = 'file';


            newFileInput.name =
                `items[${currentReceiveIndex}][attached_file_url]`;


            newFileInput.style.display =
                'none';


            const dataTransfer =
                new DataTransfer();


            dataTransfer.items.add(file);


            newFileInput.files =
                dataTransfer.files;


            document
                .getElementById('expenseForm')
                .appendChild(newFileInput);


            // =====================================================
            // FIND CURRENT ROW
            // =====================================================

            const row =
                $(
                    `.addReceiveBtn[data-index="${currentReceiveIndex}"]`
                ).closest('tr');


            // =====================================================
            // CHANGE ADD RECEIVE BUTTON
            // =====================================================

            row
                .find('.addReceiveBtn')
                .removeClass('btn-outline-primary')
                .addClass('btn-secondary')
                .html(
                    '<i class="fa-solid fa-check me-1"></i> Received'
                );


            // =====================================================
            // SHOW VIEW BUTTON
            // =====================================================

            const viewButton =
                row.find('.viewReceiveBtn');


            viewButton
                .removeClass('d-none');


            viewButton.data(
                'file',
                file
            );


            // =====================================================
            // CLOSE MODAL
            // =====================================================

            const modalElement =
                document.getElementById(
                    'receiveModal'
                );


            const modal =
                bootstrap.Modal.getInstance(
                    modalElement
                );


            if (modal) {

                modal.hide();

            }

        }
    );


    // =============================================================
    // VIEW RECEIVE
    // =============================================================

    $(document).on(
        'click',
        '.viewReceiveBtn',
        function() {

            const file =
                $(this).data('file');


            // Hide all

            $('#receivePdfPreview').hide();

            $('#receiveImagePreview').hide();

            $('#receiveOtherPreview').hide();

            $('#receiveNoFile').hide();

            $('#receiveFileInfo').hide();


            if (!file) {

                $('#receiveNoFile').show();

                return;

            }


            // File information

            $('#receiveFileName')
                .text(file.name);

            $('#receiveFileInfo')
                .show();


            // Browser URL

            const fileUrl =
                URL.createObjectURL(file);


            const extension =
                file.name
                .split('.')
                .pop()
                .toLowerCase();


            // =====================================================
            // PDF
            // =====================================================

            if (extension === 'pdf') {

                $('#receivePdfPreview')
                    .attr('src', fileUrl)
                    .show();

            }


            // =====================================================
            // IMAGE
            // =====================================================
            else if (
                extension === 'jpg' ||
                extension === 'jpeg' ||
                extension === 'png'
            ) {

                $('#receiveImagePreview')
                    .attr('src', fileUrl)
                    .show();

            }


            // =====================================================
            // OTHER
            // =====================================================
            else {

                $('#receiveOtherFileName')
                    .text(file.name);


                $('#receiveDownloadLink')
                    .attr('href', fileUrl);


                $('#receiveOtherPreview')
                    .show();

            }

        }
    );


    // =============================================================
    // CLEAR VIEW MODAL
    // =============================================================

    $('#viewReceiveModal').on(
        'hidden.bs.modal',
        function() {

            $('#receivePdfPreview')
                .attr('src', '')
                .hide();


            $('#receiveImagePreview')
                .attr('src', '')
                .hide();


            $('#receiveDownloadLink')
                .attr('href', '#');


            $('#receiveOtherPreview')
                .hide();


            $('#receiveNoFile')
                .hide();


            $('#receiveFileInfo')
                .hide();

        }
    );


    // =============================================================
    // FORM SUBMIT VALIDATION
    // =============================================================

    $('#expenseForm').on(
        'submit',
        function() {

            let valid = true;


            $('#itemsTableBody tr').each(function() {

                const expenseType =
                    $(this)
                    .find('select[name*="[expense_type_id]"]')
                    .val();


                const cost =
                    $(this)
                    .find('.expense-cost')
                    .val();


                if (!expenseType || !cost) {

                    valid = false;

                }

            });


            if (!valid) {

                alert(
                    'Please complete all required expense item fields.'
                );

                return false;

            }

        }
    );


    // Initial total

    calculateTotal();

});
</script>

@endsection