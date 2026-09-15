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

                        {{-- ================= CARD HEADER ================= --}}
                        <div class="card-header">

                            <p class="fw-bold mb-0" style="font-size:20px">
                                @lang('localizationkeys.CreateAsset')
                            </p>

                        </div>


                        {{-- ================= CARD BODY ================= --}}
                        <div class="card-body">

                            <form
                                action="{{ route('roomassets.store') }}"
                                method="POST"
                                enctype="multipart/form-data"
                                id="roomAssetForm">

                                @csrf


                                {{-- ================================================= --}}
                                {{-- ASSET HEADER --}}
                                {{-- ================================================= --}}

                                <div class="mb-3">

                                    <label class="form-label">
                                        @lang('localizationkeys.AssetCode')

                                        <span class="text-danger">*</span>
                                    </label>

                                    <input
                                        type="text"
                                        name="asset_header_name"
                                        class="form-control"
                                        placeholder="e.g. Science Lab Assets"
                                        value="{{ old('asset_header_name') }}"
                                        required>

                                </div>


                                {{-- ================================================= --}}
                                {{-- CLASS --}}
                                {{-- ================================================= --}}

                                {{-- Class --}}
                                    <div class="mb-3">
                                        <label class="form-label">@lang('localizationkeys.AssignToClass')</label>
                                        <select name="class_id" id="inputAssignToClass" class="form-select" required>
                                            <option selected disabled>@lang('localizationkeys.ClassPlaceholder')</option>
                                            @foreach ($school_classes as $school_class)
                                                <option value="{{ $school_class->id }}">{{ $school_class->class_name }}</option>
                                            @endforeach
                                        </select>
                                    </div>



                                {{-- ================================================= --}}
                                {{-- REMARKS --}}
                                {{-- ================================================= --}}

                                <div class="mb-4">

                                    <label class="form-label">
                                        @lang('localizationkeys.Remarks')
                                    </label>

                                    <textarea
                                        name="remarks"
                                        rows="3"
                                        class="form-control"
                                        placeholder="Any notes or remarks...">{{ old('remarks') }}</textarea>

                                </div>


                                {{-- ================================================= --}}
                                {{-- ASSET ITEMS --}}
                                {{-- ================================================= --}}

                                <div class="mb-4">

                                    <label class="form-label fw-bold">
                                        @lang('localizationkeys.AssetItems')
                                    </label>


                                    <div class="table-responsive">

                                        <table
                                            class="table table-bordered table-hover align-middle text-center"
                                            id="itemsTable">

                                            <thead class="table-light fw-semibold">

                                                <tr>

                                                    <th>
                                                        @lang('localizationkeys.Assets')
                                                    </th>

                                                    <th>
                                                        @lang('localizationkeys.Type')
                                                    </th>

                                                    <th>
                                                        @lang('localizationkeys.Count')
                                                    </th>

                                                    <th>
                                                        @lang('localizationkeys.Cost')
                                                    </th>

                                                    <th>
                                                        @lang('localizationkeys.PurchaseDate')
                                                    </th>

                                                    <th>
                                                        @lang('localizationkeys.Status')
                                                    </th>

                                                    <th>
                                                        @lang('localizationkeys.Remarks')
                                                    </th>

                                                    <th style="min-width:230px">
                                                        @lang('localizationkeys.Actions')
                                                    </th>

                                                </tr>

                                            </thead>


                                            <tbody id="itemsTableBody">


                                                {{-- ================================================= --}}
                                                {{-- FIRST ITEM --}}
                                                {{-- ================================================= --}}

                                                <tr data-index="0">


                                                    {{-- ASSET --}}
                                                    <td>

                                                        <select
                                                            name="items[0][asset_id]"
                                                            class="form-select asset-select"
                                                            data-index="0"
                                                            required>

                                                            <option
                                                                value=""
                                                                disabled
                                                                selected>

                                                                @lang('localizationkeys.Select')

                                                            </option>

                                                            @foreach ($assets as $asset)

                                                                <option
                                                                    value="{{ $asset->id }}">

                                                                    {{ $asset->asset_name }}

                                                                </option>

                                                            @endforeach

                                                        </select>

                                                    </td>


                                                    {{-- ASSET TYPE --}}
                                                    <td>

                                                        <input
                                                            type="text"
                                                            name="items[0][asset_type]"
                                                            class="form-control asset-type"
                                                            readonly>

                                                    </td>


                                                    {{-- COUNT --}}
                                                    <td>

                                                        <input
                                                            type="number"
                                                            class="form-control"
                                                            name="items[0][number_of_count]"
                                                            min="1"
                                                            placeholder="Count"
                                                            required>

                                                    </td>


                                                    {{-- COST --}}
                                                    <td>

                                                        <input
                                                            type="number"
                                                            class="form-control"
                                                            name="items[0][asset_cost]"
                                                            min="0"
                                                            step="0.01"
                                                            placeholder="Cost"
                                                            required>

                                                    </td>


                                                    {{-- PURCHASE DATE --}}
                                                    <td>

                                                        <input
                                                            type="text"
                                                            class="form-control purchased-date"
                                                            name="items[0][purchased_date]"
                                                            autocomplete="off"
                                                            placeholder="dd/mm/yyyy"
                                                            required>

                                                    </td>


                                                    {{-- STATUS --}}
                                                    <td>

                                                        <select
                                                            name="items[0][asset_status]"
                                                            class="form-select"
                                                            required>

                                                            <option
                                                                value=""
                                                                disabled
                                                                selected>

                                                                @lang('localizationkeys.Status')

                                                            </option>

                                                            <option value="New">
                                                                @lang('localizationkeys.New')
                                                            </option>

                                                            <option value="Used">
                                                                @lang('localizationkeys.Used')
                                                            </option>

                                                        </select>

                                                    </td>


                                                    {{-- REMARKS --}}
                                                    <td>

                                                        <textarea
                                                            name="items[0][remarks]"
                                                            class="form-control"
                                                            rows="1"
                                                            placeholder="Any notes"></textarea>

                                                    </td>


                                                    {{-- ACTIONS --}}
                                                    <td>

                                                        <div class="d-flex justify-content-center gap-1 flex-wrap">


                                                            {{-- DELETE --}}
                                                            <button
                                                                type="button"
                                                                class="btn btn-danger btn-sm deleteRowBtn">

                                                                <i class="fa-solid fa-trash me-1"></i>

                                                                @lang('localizationkeys.Delete')

                                                            </button>


                                                            {{-- ADD RECEIVE --}}
                                                            <button
                                                                type="button"
                                                                class="btn btn-outline-primary btn-sm addReceiveBtn"
                                                                data-index="0"
                                                                data-bs-toggle="modal"
                                                                data-bs-target="#receiveModal">
                                                                Add Receive

                                                            </button>


                                                        </div>

                                                    </td>

                                                </tr>

                                            </tbody>

                                        </table>

                                    </div>


                                    {{-- ================================================= --}}
                                    {{-- FORM BUTTONS --}}
                                    {{-- ================================================= --}}

                                    <div class="d-flex justify-content-start flex-wrap">

                                        {{-- ADD ITEM --}}
                                        <button
                                            type="button"
                                            class="btn btn-outline-primary mt-2"
                                            id="addRowBtn">

                                            <i class="fa-solid fa-plus me-1"></i>

                                            @lang('localizationkeys.AddItem')

                                        </button>


                                        {{-- CREATE --}}
                                        <button
                                            type="submit"
                                            class="btn btn-outline-primary mt-2 ms-2">

                                            <i class="fa-solid fa-check me-1"></i>

                                            @lang('localizationkeys.CreateAsset')

                                        </button>


                                        {{-- CANCEL --}}
                                        <a
                                            href="{{ route('roomassets.list') }}"
                                            class="btn btn-outline-danger mt-2 ms-2">

                                            <i class="fa-solid fa-xmark me-1"></i>

                                            @lang('localizationkeys.Cancel')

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

<div
    class="modal fade"
    id="receiveModal"
    tabindex="-1"
    aria-labelledby="receiveModalLabel"
    aria-hidden="true">

    <div class="modal-dialog modal-dialog-centered">

        <div class="modal-content">


            {{-- HEADER --}}
            <div class="modal-header">

                <h5
                    class="modal-title"
                    id="receiveModalLabel">

                    <i class="fa-solid fa-paperclip me-2"></i>

                    Add Receive

                </h5>

                <button
                    type="button"
                    class="btn-close"
                    data-bs-dismiss="modal"
                    aria-label="Close">
                </button>

            </div>


            {{-- BODY --}}
            <div class="modal-body">

                <div class="mb-3">

                    <label class="form-label fw-semibold">

                        Attach Receive File

                        <span class="text-danger">*</span>

                    </label>

                    <input
                        type="file"
                        id="receiveFileInput"
                        class="form-control"
                        accept=".pdf,.doc,.docx,.xls,.xlsx,.jpg,.jpeg,.png">

                    <small class="text-muted">

                        PDF, Word, Excel, JPG and PNG files are allowed.

                        Maximum 10MB.

                    </small>

                </div>

            </div>


            {{-- FOOTER --}}
            <div class="modal-footer">

                <button
                    type="button"
                    class="btn btn-outline-secondary"
                    data-bs-dismiss="modal">

                    Cancel

                </button>


                <button
                    type="button"
                    class="btn btn-primary"
                    id="saveReceiveBtn">

                    <i class="fa-solid fa-check me-1"></i>

                    Add Receive

                </button>

            </div>

        </div>

    </div>

</div>

{{-- =============================================================== --}}
{{-- JAVASCRIPT --}}
{{-- =============================================================== --}}

<script>

$(document).ready(function () {


    // =============================================================
    // ASSET TYPE MAP
    // =============================================================

    const assetTypeMap = @json(
        collect($assets)->mapWithKeys(
            fn($a) => [$a->id => $a->asset_type]
        )
    );


    // =============================================================
    // ASSET OPTIONS
    // =============================================================

    const assetOptions = `
        @foreach ($assets as $asset)

            <option value="{{ $asset->id }}">
                {{ $asset->asset_name }}
            </option>

        @endforeach
    `;


    // =============================================================
    // LOAD SECTIONS WHEN CLASS CHANGES
    // =============================================================

    $('#inputAssignToClass').on('change', function () {

        const classId = $(this).val();

        const url =
            '{{ route("get.sections.courses.by.classId", "classId") }}'
                .replace('classId', classId);


        $.ajax({

            url: url,

            type: 'GET',

            dataType: 'json',

            success: function (response) {

                const dropdown =
                    $('#inputAssignToSection');


                dropdown
                    .empty()
                    .append(
                        '<option value="" disabled selected>Please select a section</option>'
                    );


                if (response.sections) {

                    response.sections.forEach(function (section) {

                        dropdown.append(

                            `<option value="${section.id}">
                                ${section.section_name}
                            </option>`

                        );

                    });

                }

            },

            error: function () {

                console.log('Unable to load sections.');

            }

        });

    });



    // =============================================================
    // AUTO SET ASSET TYPE
    // =============================================================

    $(document).on(
        'change',
        '.asset-select',
        function () {

            const assetId =
                $(this).val();

            const index =
                $(this).data('index');


            const assetType =
                assetTypeMap[assetId] || '';


            $(
                `input[name="items[${index}][asset_type]"]`
            ).val(assetType);

        }
    );



    // =============================================================
    // ADD NEW ITEM ROW
    // =============================================================

    let itemIndex = 1;


    $('#addRowBtn').on('click', function () {


        const row = `

            <tr data-index="${itemIndex}">


                {{-- ASSET --}}
                <td>

                    <select
                        name="items[${itemIndex}][asset_id]"
                        class="form-select asset-select"
                        data-index="${itemIndex}"
                        required>

                        <option
                            value=""
                            disabled
                            selected>

                            @lang('localizationkeys.Select')

                        </option>

                        ${assetOptions}

                    </select>

                </td>


                {{-- TYPE --}}
                <td>

                    <input
                        type="text"
                        name="items[${itemIndex}][asset_type]"
                        class="form-control asset-type"
                        readonly>

                </td>


                {{-- COUNT --}}
                <td>

                    <input
                        type="number"
                        class="form-control"
                        name="items[${itemIndex}][number_of_count]"
                        min="1"
                        placeholder="Count"
                        required>

                </td>


                {{-- COST --}}
                <td>

                    <input
                        type="number"
                        class="form-control"
                        name="items[${itemIndex}][asset_cost]"
                        min="0"
                        step="0.01"
                        placeholder="Cost"
                        required>

                </td>


                {{-- DATE --}}
                <td>

                    <input
                        type="text"
                        class="form-control purchased-date"
                        name="items[${itemIndex}][purchased_date]"
                        placeholder="dd/mm/yyyy"
                        autocomplete="off"
                        required>

                </td>


                {{-- STATUS --}}
                <td>

                    <select
                        name="items[${itemIndex}][asset_status]"
                        class="form-select"
                        required>

                        <option
                            value=""
                            disabled
                            selected>

                            @lang('localizationkeys.Status')

                        </option>

                        <option value="New">
                            @lang('localizationkeys.New')
                        </option>

                        <option value="Used">
                            @lang('localizationkeys.Used')
                        </option>

                    </select>

                </td>


                {{-- REMARKS --}}
                <td>

                    <textarea
                        name="items[${itemIndex}][remarks]"
                        class="form-control"
                        rows="1"
                        placeholder="Any notes"></textarea>

                </td>


                {{-- ACTIONS --}}
                <td>

                    <div
                        class="d-flex justify-content-center gap-1 flex-wrap">


                        {{-- DELETE --}}
                        <button
                            type="button"
                            class="btn btn-danger btn-sm deleteRowBtn">

                            <i class="fa-solid fa-trash me-1"></i>

                            @lang('localizationkeys.Delete')

                        </button>


                        {{-- ADD RECEIVE --}}
                        <button
                            type="button"
                            class="btn btn-outline-primary btn-sm addReceiveBtn"
                            data-index="${itemIndex}"
                            data-bs-toggle="modal"
                            data-bs-target="#receiveModal">

                            Add Receive

                        </button>


                    </div>

                </td>

            </tr>

        `;


        $('#itemsTableBody').append(row);


        // Initialize flatpickr for new row

        flatpickr(
            `#itemsTableBody tr:last-child .purchased-date`,
            {
                enableTime: false,
                dateFormat: "d/m/Y",
                allowInput: true
            }
        );


        itemIndex++;

    });



    // =============================================================
    // DELETE ROW
    // =============================================================

    $(document).on(
        'click',
        '.deleteRowBtn',
        function () {

            const rows =
                $('#itemsTableBody tr');


            // Don't allow deleting the last row

            if (rows.length <= 1) {

                alert('At least one asset item is required.');

                return;

            }


            $(this)
                .closest('tr')
                .remove();

        }
    );



    // =============================================================
    // INITIAL DATE PICKER
    // =============================================================

    flatpickr(
        '#itemsTableBody .purchased-date',
        {
            enableTime: false,
            dateFormat: "d/m/Y",
            allowInput: true
        }
    );



    // =============================================================
    // RECEIVE VARIABLES
    // =============================================================

    let currentReceiveIndex = null;



    // =============================================================
    // OPEN ADD RECEIVE MODAL
    // =============================================================

    $(document).on(
        'click',
        '.addReceiveBtn',
        function () {

            currentReceiveIndex =
                $(this).data('index');


            // Clear file input

            $('#receiveFileInput').val('');

        }
    );



    // =============================================================
    // SAVE RECEIVE FILE
    // =============================================================

    $('#saveReceiveBtn').on(
        'click',
        function () {


            if (
                currentReceiveIndex === null ||
                currentReceiveIndex === undefined
            ) {

                alert('Unable to determine asset row.');

                return;

            }


            const fileInput =
                $('#receiveFileInput')[0];


            if (!fileInput.files.length) {

                alert('Please select a receive file.');

                return;

            }


            const file =
                fileInput.files[0];


            // Maximum 10MB

            const maxSize =
                10 * 1024 * 1024;


            if (file.size > maxSize) {

                alert('File size must not exceed 10MB.');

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


            // Copy file

            const dataTransfer =
                new DataTransfer();


            dataTransfer.items.add(file);


            newFileInput.files =
                dataTransfer.files;


            // Add hidden input to form

            document
                .getElementById('roomAssetForm')
                .appendChild(newFileInput);



            // =====================================================
            // GET CURRENT ROW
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
            // SHOW VIEW RECEIVE BUTTON
            // =====================================================

            const viewButton =
                row.find('.viewReceiveBtn');


            viewButton
                .removeClass('d-none');


            // Store File object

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
        function () {


            const file =
                $(this).data('file');


            // Hide everything first

            $('#receivePdfPreview').hide();
            $('#receiveImagePreview').hide();
            $('#receiveOtherPreview').hide();
            $('#receiveNoFile').hide();
            $('#receiveFileInfo').hide();


            if (!file) {

                $('#receiveNoFile').show();

                return;

            }


            // =====================================================
            // FILE INFORMATION
            // =====================================================

            $('#receiveFileName')
                .text(file.name);


            $('#receiveFileInfo')
                .show();



            // =====================================================
            // CREATE BROWSER URL
            // =====================================================

            const fileUrl =
                URL.createObjectURL(file);


            const fileName =
                file.name;


            const extension =
                fileName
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
            // WORD / EXCEL / OTHER
            // =====================================================

            else {


                $('#receiveOtherFileName')
                    .text(fileName);


                $('#receiveDownloadLink')
                    .attr('href', fileUrl);


                $('#receiveOtherPreview')
                    .show();

            }

        }
    );



    // =============================================================
    // CLEAN OBJECT URL WHEN MODAL CLOSES
    // =============================================================

    $('#viewReceiveModal').on(
        'hidden.bs.modal',
        function () {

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



});

</script>

@endsection
