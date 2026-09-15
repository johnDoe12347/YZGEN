@extends('layouts.app')

@section('content')

<div class="container-fluid">

    <div class="row justify-content-start">

        {{-- LEFT MENU --}}
        @include('layouts.left-menu')


        {{-- MAIN CONTENT --}}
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

                                Edit Expense

                            </p>

                        </div>


                        {{-- ===================================================== --}}
                        {{-- CARD BODY --}}
                        {{-- ===================================================== --}}

                        <div class="card-body">

                            <form action="{{ route('expenses.update', $expense->id) }}" method="POST"
                                enctype="multipart/form-data" id="expenseForm">

                                @csrf

                                @method('PUT')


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
                                        value="{{ old('expense_header_name', $expense->expense_header_name) }}"
                                        required>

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
                                        placeholder="Enter expense description...">{{ old('expense_header_description', $expense->expense_header_description) }}</textarea>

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

                                    @php

                                    $expenseDate = old(
                                    'expensed_at',
                                    $expense->expensed_at
                                    ? \Carbon\Carbon::parse(
                                    $expense->expensed_at
                                    )->format('d/m/Y')
                                    : ''
                                    );

                                    @endphp

                                    <input type="text" name="expensed_at" id="expensedAt" class="form-control"
                                        placeholder="dd/mm/yyyy" value="{{ $expenseDate }}" autocomplete="off" required>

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
                                        placeholder="Any notes or remarks...">{{ old('notes', $expense->notes) }}</textarea>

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

                                                    <th style="min-width:320px">
                                                        Actions
                                                    </th>

                                                </tr>

                                            </thead>


                                            <tbody id="itemsTableBody">


                                                @forelse (
                                                $expense->expenseItems
                                                as $index => $item
                                                )

                                                <tr data-index="{{ $index }}" data-item-id="{{ $item->id }}">


                                                    {{-- ================================================= --}}
                                                    {{-- HIDDEN ITEM ID --}}
                                                    {{-- ================================================= --}}

                                                    <input type="hidden" name="items[{{ $index }}][id]"
                                                        value="{{ $item->id }}">


                                                    {{-- ================================================= --}}
                                                    {{-- EXISTING ATTACHMENT --}}
                                                    {{-- IMPORTANT --}}
                                                    {{-- ================================================= --}}

                                                    @if (!empty($item->attached_file_url))

                                                    <input type="hidden"
                                                        name="items[{{ $index }}][existing_attached_file_url]"
                                                        value="{{ $item->attached_file_url }}"
                                                        class="existing-attachment-input" data-index="{{ $index }}">

                                                    @endif


                                                    {{-- ================================================= --}}
                                                    {{-- EXPENSE TYPE --}}
                                                    {{-- ================================================= --}}

                                                    <td>

                                                        <select name="items[{{ $index }}][expense_type_id]"
                                                            class="form-select" required>

                                                            <option value="" disabled>

                                                                Select Expense Type

                                                            </option>

                                                            @foreach ($expense_types as $expense_type)

                                                            <option value="{{ $expense_type->id }}" {{ old(
                                                                            "items.$index.expense_type_id",
                                                                            $item->expense_type_id
                                                                        ) == $expense_type->id
                                                                            ? 'selected'
                                                                            : '' }}>

                                                                {{ $expense_type->expense_type_name }}

                                                            </option>

                                                            @endforeach

                                                        </select>

                                                        @error("items.$index.expense_type_id")

                                                        <div class="text-danger small">

                                                            {{ $message }}

                                                        </div>

                                                        @enderror

                                                    </td>


                                                    {{-- ================================================= --}}
                                                    {{-- COUNT --}}
                                                    {{-- ================================================= --}}

                                                    <td>

                                                        <input type="number" name="items[{{ $index }}][count]"
                                                            class="form-control" min="1" placeholder="Count" value="{{ old(
                                                                    "items.$index.count",
                                                                    $item->count
                                                                ) }}">

                                                    </td>


                                                    {{-- ================================================= --}}
                                                    {{-- COST --}}
                                                    {{-- ================================================= --}}

                                                    <td>

                                                        <input type="number"
                                                            name="items[{{ $index }}][expense_cost_amount]"
                                                            class="form-control expense-cost" min="0" step="0.01"
                                                            placeholder="0.00" value="{{ old(
                                                                    "items.$index.expense_cost_amount",
                                                                    $item->expense_cost_amount
                                                                ) }}" required>

                                                    </td>


                                                    {{-- ================================================= --}}
                                                    {{-- NOTES --}}
                                                    {{-- ================================================= --}}

                                                    <td>

                                                        <textarea name="items[{{ $index }}][notes]" class="form-control"
                                                            rows="1" placeholder="Item notes">{{ old(
                                                                    "items.$index.notes",
                                                                    $item->notes
                                                                ) }}</textarea>

                                                    </td>


                                                    {{-- ================================================= --}}
                                                    {{-- ACTIONS --}}
                                                    {{-- ================================================= --}}

                                                    <td>

                                                        <div class="d-flex justify-content-center gap-1 flex-wrap">


                                                            {{-- DELETE --}}
                                                            <button type="button"
                                                                class="btn btn-danger btn-sm deleteRowBtn">

                                                                <i class="fa-solid fa-trash me-1"></i>

                                                                Delete

                                                            </button>


                                                            {{-- ================================================= --}}
                                                            {{-- RECEIVE BUTTON --}}
                                                            {{-- ================================================= --}}

                                                            <button type="button"
                                                                class="btn btn-outline-primary btn-sm addReceiveBtn"
                                                                data-index="{{ $index }}"
                                                                data-existing-file="{{ !empty($item->attached_file_url) ? asset($item->attached_file_url) : '' }}"
                                                                data-existing-path="{{ $item->attached_file_url ?? '' }}"
                                                                data-bs-toggle="modal" data-bs-target="#receiveModal">

                                                                <i class="fa-solid fa-paperclip me-1"></i>

                                                                {{ !empty($item->attached_file_url)
                                                                        ? 'Replace File'
                                                                        : 'Add Receive' }}

                                                            </button>


                                                            {{-- ================================================= --}}
                                                            {{-- EXISTING FILE VIEW --}}
                                                            {{-- ================================================= --}}

                                                            @if (!empty($item->attached_file_url))

                                                            @php

                                                            $existingFilePath =
                                                            $item->attached_file_url;

                                                            $existingFileUrl =
                                                            asset(
                                                            $existingFilePath
                                                            );

                                                            $existingExtension =
                                                            strtolower(
                                                            pathinfo(
                                                            $existingFilePath,
                                                            PATHINFO_EXTENSION
                                                            )
                                                            );

                                                            $existingFileName =
                                                            basename(
                                                            $existingFilePath
                                                            );

                                                            @endphp


                                                            <button type="button"
                                                                class="btn btn-secondary btn-sm existingViewReceiveBtn"
                                                                data-file="{{ $existingFileUrl }}"
                                                                data-extension="{{ $existingExtension }}"
                                                                data-filename="{{ $existingFileName }}"
                                                                data-bs-toggle="modal"
                                                                data-bs-target="#viewReceiveModal">

                                                                <i class="fa-solid fa-eye me-1"></i>

                                                                View

                                                            </button>

                                                            @endif


                                                            {{-- ================================================= --}}
                                                            {{-- NEW FILE VIEW --}}
                                                            {{-- ================================================= --}}

                                                            <button type="button"
                                                                class="btn btn-success btn-sm viewReceiveBtn d-none"
                                                                data-index="{{ $index }}" data-bs-toggle="modal"
                                                                data-bs-target="#viewReceiveModal">

                                                                <i class="fa-solid fa-eye me-1"></i>

                                                                View New

                                                            </button>

                                                        </div>

                                                    </td>

                                                </tr>

                                                @empty


                                                {{-- ================================================= --}}
                                                {{-- FALLBACK --}}
                                                {{-- ================================================= --}}

                                                <tr data-index="0">


                                                    <td>

                                                        <select name="items[0][expense_type_id]" class="form-select"
                                                            required>

                                                            <option value="" selected disabled>

                                                                Select Expense Type

                                                            </option>

                                                            @foreach ($expense_types as $expense_type)

                                                            <option value="{{ $expense_type->id }}">

                                                                {{ $expense_type->expense_type_name }}

                                                            </option>

                                                            @endforeach

                                                        </select>

                                                    </td>


                                                    <td>

                                                        <input type="number" name="items[0][count]" class="form-control"
                                                            min="1" placeholder="Count">

                                                    </td>


                                                    <td>

                                                        <input type="number" name="items[0][expense_cost_amount]"
                                                            class="form-control expense-cost" min="0" step="0.01"
                                                            placeholder="0.00" required>

                                                    </td>


                                                    <td>

                                                        <textarea name="items[0][notes]" class="form-control" rows="1"
                                                            placeholder="Item notes"></textarea>

                                                    </td>


                                                    <td>

                                                        <div class="d-flex justify-content-center gap-1 flex-wrap">

                                                            <button type="button"
                                                                class="btn btn-danger btn-sm deleteRowBtn">

                                                                <i class="fa-solid fa-trash me-1"></i>

                                                                Delete

                                                            </button>


                                                            <button type="button"
                                                                class="btn btn-outline-primary btn-sm addReceiveBtn"
                                                                data-index="0" data-existing-file=""
                                                                data-bs-toggle="modal" data-bs-target="#receiveModal">

                                                                <i class="fa-solid fa-paperclip me-1"></i>

                                                                Add Receive

                                                            </button>


                                                            <button type="button"
                                                                class="btn btn-success btn-sm viewReceiveBtn d-none"
                                                                data-index="0" data-bs-toggle="modal"
                                                                data-bs-target="#viewReceiveModal">

                                                                <i class="fa-solid fa-eye me-1"></i>

                                                                View New

                                                            </button>

                                                        </div>

                                                    </td>

                                                </tr>

                                                @endforelse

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
                                    {{-- BUTTONS --}}
                                    {{-- ================================================= --}}

                                    <div class="d-flex justify-content-start flex-wrap mt-3">

                                        <button type="button" class="btn btn-outline-primary mt-2" id="addRowBtn">

                                            <i class="fa-solid fa-plus me-1"></i>

                                            Add Item

                                        </button>


                                        <button type="submit" class="btn btn-outline-primary mt-2 ms-2">

                                            <i class="fa-solid fa-check me-1"></i>

                                            Update Expense

                                        </button>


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
{{-- RECEIVE MODAL --}}
{{-- =============================================================== --}}

<div class="modal fade" id="receiveModal" tabindex="-1" aria-labelledby="receiveModalLabel" aria-hidden="true">

    <div class="modal-dialog modal-dialog-centered">

        <div class="modal-content">


            <div class="modal-header">

                <h5 class="modal-title" id="receiveModalLabel">

                    <i class="fa-solid fa-paperclip me-2"></i>

                    Add / Replace Receive

                </h5>

                <button type="button" class="btn-close" data-bs-dismiss="modal">
                </button>

            </div>


            <div class="modal-body">

                <div class="mb-3">

                    <label class="form-label fw-semibold">

                        Attach Expense File

                    </label>

                    <input type="file" id="receiveFileInput" class="form-control"
                        accept=".pdf,.doc,.docx,.xls,.xlsx,.jpg,.jpeg,.png,.gif,.webp">

                    <small class="text-muted">

                        PDF, Word, Excel, JPG and PNG files are allowed.
                        Maximum 10MB.

                    </small>

                </div>


                {{-- EXISTING FILE MESSAGE --}}

                <div id="existingFileMessage" class="alert alert-light border" style="display:none;">

                    <i class="fa-solid fa-file me-1"></i>

                    Existing attachment will be kept unless you select
                    a new file.

                </div>

            </div>


            <div class="modal-footer">

                <button type="button" class="btn btn-outline-secondary" data-bs-dismiss="modal">

                    Cancel

                </button>


                <button type="button" class="btn btn-primary" id="saveReceiveBtn">

                    <i class="fa-solid fa-check me-1"></i>

                    Save File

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


            <div class="modal-body text-center">


                {{-- FILE INFO --}}

                <div id="receiveFileInfo" class="alert alert-light text-start" style="display:none;">

                    <strong>File:</strong>

                    <span id="receiveFileName"></span>

                </div>


                {{-- PDF --}}

                <iframe id="receivePdfPreview" src="" style="
                        width:100%;
                        height:600px;
                        display:none;
                        border:1px solid #ddd;
                    ">
                </iframe>


                {{-- IMAGE --}}

                <div id="receiveImageContainer" style="display:none;">

                    <img id="receiveImagePreview" src="" alt="Receive File" class="img-fluid rounded" style="
                            max-width:100%;
                            max-height:600px;
                            object-fit:contain;
                        ">

                </div>


                {{-- OTHER --}}

                <div id="receiveOtherPreview" style="display:none;">

                    <i class="fa-solid fa-file fa-4x text-secondary mb-3">
                    </i>

                    <div>

                        <strong id="receiveOtherFileName"></strong>

                    </div>

                    <a href="#" id="receiveDownloadLink" class="btn btn-primary mt-3" target="_blank">

                        <i class="fa-solid fa-download me-1"></i>

                        Open / Download File

                    </a>

                </div>


                {{-- NO FILE --}}

                <div id="receiveNoFile" class="text-center text-muted" style="display:none;">

                    No receive file available.

                </div>

            </div>


            <div class="modal-footer">

                <a href="#" id="modalOpenFile" target="_blank" class="btn btn-primary" style="display:none;">

                    <i class="fa-solid fa-up-right-from-square me-1"></i>

                    Open File

                </a>


                <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">

                    Close

                </button>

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
    // EXPENSE TYPE OPTIONS
    // =============================================================

    const expenseTypeOptions = `

        <option value="" selected disabled>
            Select Expense Type
        </option>

        @foreach ($expense_types as $expense_type)

            <option value="{{ $expense_type->id }}">

                {{ $expense_type->expense_type_name }}

            </option>

        @endforeach

    `;


    // =============================================================
    // ITEM INDEX
    // =============================================================

    let itemIndex = {
        {
            $expense - > expenseItems - > count() > 0 ?
                $expense - > expenseItems - > count() :
                1
        }
    };


    // =============================================================
    // CURRENT RECEIVE INDEX
    // =============================================================

    let currentReceiveIndex = null;


    // =============================================================
    // DATE PICKER
    // =============================================================

    flatpickr('#expensedAt', {

        enableTime: false,

        dateFormat: 'd/m/Y',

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

                        ${expenseTypeOptions}

                    </select>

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

                    <textarea
                        name="items[${itemIndex}][notes]"
                        class="form-control"
                        rows="1"
                        placeholder="Item notes"></textarea>

                </td>


                <td>

                    <div class="d-flex justify-content-center gap-1 flex-wrap">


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
                            data-existing-file=""
                            data-bs-toggle="modal"
                            data-bs-target="#receiveModal">

                            <i class="fa-solid fa-paperclip me-1"></i>

                            Add Receive

                        </button>


                        <button
                            type="button"
                            class="btn btn-success btn-sm viewReceiveBtn d-none"
                            data-index="${itemIndex}"
                            data-bs-toggle="modal"
                            data-bs-target="#viewReceiveModal">

                            <i class="fa-solid fa-eye me-1"></i>

                            View New

                        </button>

                    </div>

                </td>

            </tr>

        `;


        $('#itemsTableBody').append(row);


        itemIndex++;

    });


    // =============================================================
    // DELETE ROW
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


            $('#receiveFileInput')
                .val('');


            const existingFile =
                $(this).attr('data-existing-file');


            if (existingFile) {

                $('#receiveModalLabel').html(`
                    <i class="fa-solid fa-paperclip me-2"></i>
                    Replace Receive
                `);

                $('#existingFileMessage')
                    .show();

            } else {

                $('#receiveModalLabel').html(`
                    <i class="fa-solid fa-paperclip me-2"></i>
                    Add Receive
                `);

                $('#existingFileMessage')
                    .hide();

            }

        }
    );


    // =============================================================
    // SAVE RECEIVE FILE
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


            if (
                !fileInput.files ||
                !fileInput.files.length
            ) {

                alert(
                    'Please select a receive file.'
                );

                return;

            }


            const file =
                fileInput.files[0];


            // =====================================================
            // FILE EXTENSION
            // =====================================================

            const allowedExtensions = [
                'pdf',
                'doc',
                'docx',
                'xls',
                'xlsx',
                'jpg',
                'jpeg',
                'png',
                'gif',
                'webp'
            ];


            const extension =
                file.name
                .split('.')
                .pop()
                .toLowerCase();


            if (
                !allowedExtensions.includes(
                    extension
                )
            ) {

                alert(
                    'Invalid file type.'
                );

                return;

            }


            // =====================================================
            // MAX 10MB
            // =====================================================

            const maxSize =
                10 * 1024 * 1024;


            if (file.size > maxSize) {

                alert(
                    'File size must not exceed 10MB.'
                );

                return;

            }


            // =====================================================
            // REMOVE PREVIOUS NEW FILE INPUT
            // =====================================================

            const oldInput =
                document.querySelector(
                    `input[data-receive-input="${currentReceiveIndex}"]`
                );


            if (oldInput) {

                oldInput.remove();

            }


            // =====================================================
            // CREATE NEW FILE INPUT
            // =====================================================

            const newFileInput =
                document.createElement('input');


            newFileInput.type =
                'file';


            newFileInput.name =
                `items[${currentReceiveIndex}][attached_file_url]`;


            newFileInput.style.display =
                'none';


            newFileInput.setAttribute(
                'data-receive-input',
                currentReceiveIndex
            );


            const dataTransfer =
                new DataTransfer();


            dataTransfer.items.add(file);


            newFileInput.files =
                dataTransfer.files;


            document
                .getElementById('expenseForm')
                .appendChild(newFileInput);


            // =====================================================
            // FIND ROW
            // =====================================================

            const row =
                $(
                    `.addReceiveBtn[data-index="${currentReceiveIndex}"]`
                ).closest('tr');


            // =====================================================
            // UPDATE BUTTON
            // =====================================================

            row
                .find('.addReceiveBtn')
                .removeClass(
                    'btn-outline-primary'
                )
                .addClass(
                    'btn-secondary'
                )
                .html(`
                    <i class="fa-solid fa-check me-1"></i>
                    Replace File
                `);


            // =====================================================
            // SHOW NEW VIEW BUTTON
            // =====================================================

            const viewButton =
                row.find('.viewReceiveBtn');


            viewButton
                .removeClass('d-none');


            viewButton
                .data(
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
    // VIEW NEW FILE
    // =============================================================

    $(document).on(
        'click',
        '.viewReceiveBtn',
        function() {

            const file =
                $(this).data('file');


            if (!file) {

                showNoFile();

                return;

            }


            const fileUrl =
                URL.createObjectURL(file);


            const extension =
                file.name
                .split('.')
                .pop()
                .toLowerCase();


            showFilePreview(
                fileUrl,
                extension,
                file.name
            );

        }
    );


    // =============================================================
    // VIEW EXISTING FILE
    // =============================================================

    $(document).on(
        'click',
        '.existingViewReceiveBtn',
        function() {

            const fileUrl =
                $(this).data('file');


            const extension =
                String(
                    $(this).data('extension')
                ).toLowerCase();


            const fileName =
                $(this).data('filename');


            showFilePreview(
                fileUrl,
                extension,
                fileName
            );

        }
    );


    // =============================================================
    // SHOW FILE PREVIEW
    // =============================================================

    function showFilePreview(
        fileUrl,
        extension,
        fileName
    ) {


        $('#receivePdfPreview')
            .attr('src', '')
            .hide();


        $('#receiveImagePreview')
            .attr('src', '')
            .hide();


        $('#receiveImageContainer')
            .hide();


        $('#receiveOtherPreview')
            .hide();


        $('#receiveNoFile')
            .hide();


        $('#receiveFileInfo')
            .hide();


        $('#modalOpenFile')
            .attr('href', '#')
            .hide();


        $('#receiveDownloadLink')
            .attr('href', '#');


        if (!fileUrl) {

            showNoFile();

            return;

        }


        $('#receiveFileName')
            .text(
                fileName || 'Attachment'
            );


        $('#receiveFileInfo')
            .show();


        $('#modalOpenFile')
            .attr(
                'href',
                fileUrl
            )
            .show();


        // =========================================================
        // IMAGE
        // =========================================================

        if (
            [
                'jpg',
                'jpeg',
                'png',
                'gif',
                'webp'
            ].includes(extension)
        ) {

            $('#receiveImagePreview')
                .attr(
                    'src',
                    fileUrl
                )
                .show();


            $('#receiveImageContainer')
                .show();


            return;

        }


        // =========================================================
        // PDF
        // =========================================================

        if (extension === 'pdf') {

            $('#receivePdfPreview')
                .attr(
                    'src',
                    fileUrl
                )
                .show();


            return;

        }


        // =========================================================
        // OTHER
        // =========================================================

        $('#receiveOtherFileName')
            .text(
                fileName || 'Attachment'
            );


        $('#receiveDownloadLink')
            .attr(
                'href',
                fileUrl
            );


        $('#receiveOtherPreview')
            .show();

    }


    // =============================================================
    // NO FILE
    // =============================================================

    function showNoFile() {

        $('#receivePdfPreview')
            .attr('src', '')
            .hide();


        $('#receiveImagePreview')
            .attr('src', '')
            .hide();


        $('#receiveImageContainer')
            .hide();


        $('#receiveOtherPreview')
            .hide();


        $('#receiveFileInfo')
            .hide();


        $('#modalOpenFile')
            .attr('href', '#')
            .hide();


        $('#receiveNoFile')
            .show();

    }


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


            $('#receiveImageContainer')
                .hide();


            $('#receiveOtherPreview')
                .hide();


            $('#receiveNoFile')
                .hide();


            $('#receiveFileInfo')
                .hide();


            $('#modalOpenFile')
                .attr('href', '#')
                .hide();


            $('#receiveDownloadLink')
                .attr('href', '#');

        }
    );


    // =============================================================
    // FORM VALIDATION
    // =============================================================

    $('#expenseForm').on(
        'submit',
        function() {

            let valid = true;


            $('#itemsTableBody tr').each(
                function() {

                    const expenseType =
                        $(this)
                        .find(
                            'select[name*="[expense_type_id]"]'
                        )
                        .val();


                    const cost =
                        $(this)
                        .find(
                            '.expense-cost'
                        )
                        .val();


                    if (
                        !expenseType ||
                        cost === '' ||
                        cost === null
                    ) {

                        valid = false;

                    }

                }
            );


            if (!valid) {

                alert(
                    'Please complete all required expense item fields.'
                );


                return false;

            }

        }
    );


    // =============================================================
    // INITIAL TOTAL
    // =============================================================

    calculateTotal();

});
</script>

@endsection