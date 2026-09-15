@extends('layouts.app')

@section('content')

<div class="container-fluid">
    <div class="row">

        @include('layouts.left-menu')

        <div class="col">
            @include('session-messages')

            <div class="card shadow-sm">

                {{-- =========================================================
                    HEADER
                ========================================================== --}}
                <div class="card-header">
                    <p class="fw-bold mb-0" style="font-size: 20px">
                        @lang('localizationkeys.EditAsset')
                    </p>
                </div>

                <div class="card-body">

                    <form
                        action="{{ route('roomassets.update', $roomAssetHeader->id) }}"
                        method="POST"
                        enctype="multipart/form-data"
                        id="roomAssetForm"
                    >

                        @csrf
                        @method('PUT')

                        {{-- =====================================================
                            ASSET HEADER NAME
                        ====================================================== --}}
                        <div class="mb-3">

                            <label class="form-label">
                                @lang('localizationkeys.AssetCode')
                                <span class="text-danger">*</span>
                            </label>

                            <input
                                type="text"
                                name="asset_header_name"
                                class="form-control"
                                value="{{ old('asset_header_name', $roomAssetHeader->asset_header_name) }}"
                                required
                            >

                        </div>


                        {{-- Class --}}
                            <div class="mb-3">
                                <label class="form-label">@lang('localizationkeys.AssignToClass') </label>
                                <select name="class_id" id="inputAssignToClass" class="form-select" required>
                                    <option disabled selected>@lang('localizationkeys.ClassPlaceholder')</option>
                                    @foreach ($school_classes as $school_class)
                                        <option value="{{ $school_class->id }}" {{ $roomAssetHeader->class_id == $school_class->id ? 'selected' : '' }}>
                                            {{ $school_class->class_name }}
                                        </option>
                                    @endforeach
                                </select>
                            </div>


                        {{-- =====================================================
                            SECTION
                        ====================================================== --}}
                        <div class="mb-3" hidden>

                            <label class="form-label">
                                @lang('localizationkeys.AssignToSection')
                            </label>

                            <select
                                name="section_id"
                                id="inputAssignToSection"
                                class="form-select"
                            >

                                <option value="" disabled>
                                    @lang('localizationkeys.SectionPlaceholder')
                                </option>

                            </select>

                        </div>


                        {{-- =====================================================
                            HEADER REMARKS
                        ====================================================== --}}
                        <div class="mb-4">

                            <label class="form-label">
                                @lang('localizationkeys.Remarks')
                            </label>

                            <textarea
                                name="remarks"
                                class="form-control"
                                rows="3"
                            >{{ old('remarks', $roomAssetHeader->remarks) }}</textarea>

                        </div>


                        {{-- =====================================================
                            ASSET ITEMS
                        ====================================================== --}}
                        <div class="mb-4">

                            <label class="form-label fw-bold">
                                @lang('localizationkeys.AssetItems')
                            </label>

                            <div class="table-responsive">

                                <table
                                    class="table table-bordered table-hover align-middle text-center"
                                    id="itemsTable"
                                >

                                    <thead class="table-light">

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

                                            <th style="min-width: 180px;">
                                                @lang('localizationkeys.Actions')
                                            </th>

                                        </tr>

                                    </thead>


                                    <tbody id="itemsTableBody">

                                        @foreach ($roomAssetHeader->items as $index => $item)

                                            <tr>

                                                {{-- =================================================
                                                    ASSET
                                                ================================================== --}}
                                                <td>

                                                    <select
                                                        name="items[{{ $index }}][asset_id]"
                                                        class="form-select asset-select"
                                                        data-index="{{ $index }}"
                                                        required
                                                    >

                                                        <option
                                                            value=""
                                                            disabled
                                                        >
                                                            @lang('localizationkeys.Select')
                                                        </option>

                                                        @foreach ($assets as $asset)

                                                            <option
                                                                value="{{ $asset->id }}"
                                                                {{ $item->asset_id == $asset->id ? 'selected' : '' }}
                                                            >
                                                                {{ $asset->asset_name }}
                                                            </option>

                                                        @endforeach

                                                    </select>

                                                </td>


                                                {{-- =================================================
                                                    ASSET TYPE
                                                ================================================== --}}
                                                <td>

                                                    <input
                                                        type="text"
                                                        name="items[{{ $index }}][asset_type]"
                                                        class="form-control asset-type"
                                                        value="{{ $item->asset->asset_type ?? '' }}"
                                                        readonly
                                                    >

                                                </td>


                                                {{-- =================================================
                                                    COUNT
                                                ================================================== --}}
                                                <td>

                                                    <input
                                                        type="number"
                                                        class="form-control"
                                                        name="items[{{ $index }}][number_of_count]"
                                                        value="{{ $item->number_of_count }}"
                                                        min="1"
                                                        required
                                                    >

                                                </td>


                                                {{-- =================================================
                                                    COST
                                                ================================================== --}}
                                                <td>

                                                    <input
                                                        type="number"
                                                        class="form-control"
                                                        name="items[{{ $index }}][asset_cost]"
                                                        value="{{ $item->asset_cost }}"
                                                        min="0"
                                                        step="0.01"
                                                        required
                                                    >

                                                </td>


                                                {{-- =================================================
                                                    PURCHASE DATE
                                                ================================================== --}}
                                                <td>

                                                    <input
                                                        type="text"
                                                        class="form-control purchased-date"
                                                        name="items[{{ $index }}][purchased_date]"
                                                        value="{{ $item->purchased_date
                                                            ? \Carbon\Carbon::parse($item->purchased_date)->format('d/m/Y')
                                                            : '' }}"
                                                        autocomplete="off"
                                                        placeholder="dd/mm/yyyy"
                                                        required
                                                    >

                                                </td>


                                                {{-- =================================================
                                                    STATUS
                                                ================================================== --}}
                                                <td>

                                                    <select
                                                        name="items[{{ $index }}][asset_status]"
                                                        class="form-select"
                                                        required
                                                    >

                                                        <option
                                                            value=""
                                                            disabled
                                                        >
                                                            @lang('localizationkeys.Status')
                                                        </option>

                                                        <option
                                                            value="New"
                                                            {{ $item->asset_status == 'New' ? 'selected' : '' }}
                                                        >
                                                            @lang('localizationkeys.New')
                                                        </option>

                                                        <option
                                                            value="Used"
                                                            {{ $item->asset_status == 'Used' ? 'selected' : '' }}
                                                        >
                                                            @lang('localizationkeys.Used')
                                                        </option>

                                                    </select>

                                                </td>


                                                {{-- =================================================
                                                    REMARKS
                                                ================================================== --}}
                                                <td>

                                                    <textarea
                                                        name="items[{{ $index }}][remarks]"
                                                        class="form-control"
                                                        rows="1"
                                                    >{{ $item->remarks }}</textarea>

                                                </td>


                                                {{-- =================================================
                                                    ACTIONS
                                                ================================================== --}}
                                                <td>

                                                    <div class="d-flex justify-content-center gap-1 flex-wrap">

                                                        {{-- DELETE --}}
                                                        <button
                                                            type="button"
                                                            class="btn btn-danger btn-sm deleteRowBtn"
                                                        >
                                                            @lang('localizationkeys.Delete')
                                                        </button>


                                                        {{-- =================================================
                                                            EXISTING RECEIVE
                                                        ================================================== --}}
                                                        @if (!empty($item->attached_file_url))

                                                            {{-- VIEW --}}
                                                            <!-- <button
                                                                type="button"
                                                                class="btn btn-success btn-sm viewReceiveBtn"
                                                                data-file="{{ asset('storage/' . $item->attached_file_url) }}"
                                                                data-bs-toggle="modal"
                                                                data-bs-target="#viewReceiveModal"
                                                            >

                                                                <i class="fa-solid fa-eye me-1"></i>
                                                                View Receive

                                                            </button> -->


                                                            {{-- REPLACE --}}
                                                            <button
                                                                type="button"
                                                                class="btn btn-outline-primary btn-sm addReceiveBtn"
                                                                data-index="{{ $index }}"
                                                                data-existing-file="{{ asset('storage/' . $item->attached_file_url) }}"
                                                                data-bs-toggle="modal"
                                                                data-bs-target="#receiveModal"
                                                            >
                                                                Edit Receive

                                                            </button>

                                                        @else

                                                            {{-- ADD --}}
                                                            <button
                                                                type="button"
                                                                class="btn btn-outline-primary btn-sm addReceiveBtn"
                                                                data-index="{{ $index }}"
                                                                data-bs-toggle="modal"
                                                                data-bs-target="#receiveModal"
                                                            >

                                                                Add Receive

                                                            </button>

                                                        @endif

                                                    </div>

                                                </td>

                                            </tr>

                                        @endforeach

                                    </tbody>

                                </table>

                            </div>


                            {{-- =====================================================
                                MAIN BUTTONS
                            ====================================================== --}}
                            <div class="d-flex justify-content-start">

                                <button
                                    type="button"
                                    class="btn btn-outline-primary mt-2"
                                    id="addRowBtn"
                                >
                                    + @lang('localizationkeys.AddItem')
                                </button>


                                <button
                                    type="submit"
                                    class="btn btn-outline-primary mt-2 ms-2"
                                >
                                    @lang('localizationkeys.Update')
                                </button>


                                <a
                                    href="{{ route('roomassets.list') }}"
                                    class="btn btn-outline-danger mt-2 ms-2"
                                >

                                    <i class="fa-solid fa-xmark"></i>

                                    @lang('localizationkeys.Cancel')

                                </a>

                            </div>

                        </div>

                    </form>

                </div>

            </div>

        </div>

    </div>


    {{-- ================================================================
        RECEIVE MODAL
    ================================================================= --}}
    <div
        class="modal fade"
        id="receiveModal"
        tabindex="-1"
        aria-labelledby="receiveModalLabel"
        aria-hidden="true"
    >

        <div class="modal-dialog modal-dialog-centered">

            <div class="modal-content">

                <div class="modal-header">

                    <h5
                        class="modal-title"
                        id="receiveModalLabel"
                    >
                        <i class="fa-solid fa-paperclip me-2"></i>
                        Receive Attachment
                    </h5>

                    <button
                        type="button"
                        class="btn-close"
                        data-bs-dismiss="modal"
                    ></button>

                </div>


                <div class="modal-body">

                    <div class="mb-3">

                        <label class="form-label fw-semibold">
                            Attach Receive File
                        </label>

                        <input
                            type="file"
                            id="receiveFileInput"
                            class="form-control"
                            accept=".pdf,.doc,.docx,.xls,.xlsx,.jpg,.jpeg,.png"
                        >

                        <small class="text-muted">
                            PDF, Word, Excel, JPG and PNG files are allowed.
                            Maximum 10MB.
                        </small>

                    </div>

                </div>


                <div class="modal-footer">

                    <button
                        type="button"
                        class="btn btn-outline-secondary"
                        data-bs-dismiss="modal"
                    >
                        Cancel
                    </button>

                    <button
                        type="button"
                        class="btn btn-primary"
                        id="saveReceiveBtn"
                    >
                        <i class="fa-solid fa-check me-1"></i>
                        Save Receive
                    </button>

                </div>

            </div>

        </div>

    </div>



    {{-- ================================================================
        JAVASCRIPT
    ================================================================= --}}
    <script>

        $(document).ready(function () {


            /* ==========================================================
             * SECTION
             * ======================================================== */

            const sectionId = "{{ $roomAssetHeader->section_id }}";

            function loadSections(classId) {

                if (!classId) {
                    return;
                }

                const url =
                    '{{ route("get.sections.courses.by.classId", "classId") }}'
                    .replace('classId', classId);

                $.ajax({

                    url: url,

                    type: 'GET',

                    dataType: 'json',

                    success: function (response) {

                        const sectionSelect =
                            $('#inputAssignToSection');

                        sectionSelect
                            .empty()
                            .append(
                                '<option value="" disabled>Select section</option>'
                            );

                        if (response.sections) {

                            response.sections.forEach(function (section) {

                                sectionSelect.append(`
                                    <option
                                        value="${section.id}"
                                        ${section.id == sectionId ? 'selected' : ''}
                                    >
                                        ${section.section_name}
                                    </option>
                                `);

                            });

                        }

                    },

                    error: function () {

                        console.log(
                            'Unable to load sections.'
                        );

                    }

                });

            }


            $('#inputAssignToClass').on(
                'change',
                function () {

                    loadSections(
                        $(this).val()
                    );

                }
            );


            loadSections(
                $('#inputAssignToClass').val()
            );


            /* ==========================================================
             * ASSET TYPE
             * ======================================================== */

            const assetTypeMap = @json(
                collect($assets)->mapWithKeys(
                    fn($a) => [$a->id => $a->asset_type]
                )
            );


            $(document).on(
                'change',
                '.asset-select',
                function () {

                    const index =
                        $(this).data('index');

                    const assetId =
                        $(this).val();

                    $(
                        `input[name="items[${index}][asset_type]"]`
                    ).val(
                        assetTypeMap[assetId] || ''
                    );

                }
            );


            /* ==========================================================
             * ADD NEW ROW
             * ======================================================== */

            let itemIndex =
                {{ count($roomAssetHeader->items) }};


            const assetOptions = `
                @foreach ($assets as $asset)
                    <option value="{{ $asset->id }}">
                        {{ $asset->asset_name }}
                    </option>
                @endforeach
            `;


            $('#addRowBtn').on(
                'click',
                function () {

                    const row = `

                        <tr>

                            <td>

                                <select
                                    name="items[${itemIndex}][asset_id]"
                                    class="form-select asset-select"
                                    data-index="${itemIndex}"
                                    required
                                >

                                    <option
                                        value=""
                                        disabled
                                        selected
                                    >
                                        @lang('localizationkeys.Select')
                                    </option>

                                    ${assetOptions}

                                </select>

                            </td>


                            <td>

                                <input
                                    type="text"
                                    name="items[${itemIndex}][asset_type]"
                                    class="form-control asset-type"
                                    readonly
                                >

                            </td>


                            <td>

                                <input
                                    type="number"
                                    class="form-control"
                                    name="items[${itemIndex}][number_of_count]"
                                    min="1"
                                    required
                                >

                            </td>


                            <td>

                                <input
                                    type="number"
                                    class="form-control"
                                    name="items[${itemIndex}][asset_cost]"
                                    min="0"
                                    step="0.01"
                                    required
                                >

                            </td>


                            <td>

                                <input
                                    type="text"
                                    class="form-control purchased-date"
                                    name="items[${itemIndex}][purchased_date]"
                                    value="{{ date('d/m/Y') }}"
                                    placeholder="dd/mm/yyyy"
                                    autocomplete="off"
                                    required
                                >

                            </td>


                            <td>

                                <select
                                    name="items[${itemIndex}][asset_status]"
                                    class="form-select"
                                    required
                                >

                                    <option
                                        value=""
                                        disabled
                                        selected
                                    >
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


                            <td>

                                <textarea
                                    name="items[${itemIndex}][remarks]"
                                    class="form-control"
                                    rows="1"
                                ></textarea>

                            </td>


                            <td>

                                <div class="d-flex justify-content-center gap-1 flex-wrap">

                                    <button
                                        type="button"
                                        class="btn btn-danger btn-sm deleteRowBtn"
                                    >
                                        @lang('localizationkeys.Delete')
                                    </button>


                                    <button
                                        type="button"
                                        class="btn btn-outline-primary btn-sm addReceiveBtn"
                                        data-index="${itemIndex}"
                                        data-bs-toggle="modal"
                                        data-bs-target="#receiveModal"
                                    >

                                        Edit Receive

                                    </button>

                                </div>

                            </td>

                        </tr>

                    `;


                    $('#itemsTableBody').append(row);


                    flatpickr(
                        `#itemsTableBody tr:last-child .purchased-date`,
                        {
                            enableTime: false,
                            dateFormat: "d/m/Y"
                        }
                    );


                    itemIndex++;

                }
            );


            /* ==========================================================
             * DELETE ROW
             * ======================================================== */

            $(document).on(
                'click',
                '.deleteRowBtn',
                function () {

                    $(this)
                        .closest('tr')
                        .remove();

                }
            );


            /* ==========================================================
             * FLATPICKR
             * ======================================================== */

            flatpickr(
                '.purchased-date',
                {
                    enableTime: false,
                    dateFormat: "d/m/Y"
                }
            );


            /* ==========================================================
             * RECEIVE FILE
             * ======================================================== */

            let currentReceiveIndex = null;


            $(document).on(
                'click',
                '.addReceiveBtn',
                function () {

                    currentReceiveIndex =
                        $(this).data('index');

                    $('#receiveFileInput').val('');

                    const existingFile =
                        $(this).data('existing-file');

                    if (existingFile) {

                        $('#receiveModalLabel').html(`
                            <i class="fa-solid fa-paperclip me-2"></i>
                            Edit Receive
                        `);

                    } else {

                        $('#receiveModalLabel').html(`
                            <i class="fa-solid fa-paperclip me-2"></i>
                            Add Receive
                        `);

                    }

                }
            );


            /* ==========================================================
             * SAVE RECEIVE
             * ======================================================== */

            $('#saveReceiveBtn').on(
                'click',
                function () {

                    if (
                        currentReceiveIndex === null
                    ) {

                        alert(
                            'Unable to determine asset item.'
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


                    /* ----------------------------------------------
                     * File validation
                     * -------------------------------------------- */

                    const allowedExtensions = [
                        'pdf',
                        'doc',
                        'docx',
                        'xls',
                        'xlsx',
                        'jpg',
                        'jpeg',
                        'png'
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


                    /* ----------------------------------------------
                     * 10 MB
                     * -------------------------------------------- */

                    if (
                        file.size >
                        10 * 1024 * 1024
                    ) {

                        alert(
                            'File size must not exceed 10MB.'
                        );

                        return;

                    }


                    /* ----------------------------------------------
                     * Remove previous temporary input
                     * -------------------------------------------- */

                    $(
                        `.receive-upload-input[data-index="${currentReceiveIndex}"]`
                    ).remove();


                    /* ----------------------------------------------
                     * Create file input
                     * -------------------------------------------- */

                    const newFileInput =
                        document.createElement('input');


                    newFileInput.type =
                        'file';


                    newFileInput.name =
                        `items[${currentReceiveIndex}][attached_file_url]`;


                    newFileInput.className =
                        'receive-upload-input';


                    newFileInput.dataset.index =
                        currentReceiveIndex;


                    newFileInput.style.display =
                        'none';


                    const dataTransfer =
                        new DataTransfer();


                    dataTransfer.items.add(file);


                    newFileInput.files =
                        dataTransfer.files;


                    document
                        .getElementById('roomAssetForm')
                        .appendChild(newFileInput);


                    /* ----------------------------------------------
                     * Update button
                     * -------------------------------------------- */

                    const button =
                        $(
                            `.addReceiveBtn[data-index="${currentReceiveIndex}"]`
                        );


                    if (button.length) {

                        button
                            .removeClass(
                                'btn-outline-primary'
                            )
                            .addClass(
                                'btn-success'
                            )
                            .html(`
                                <i class="fa-solid fa-check me-1"></i>
                                Receive Added
                            `);

                    }


                    /* ----------------------------------------------
                     * Close modal
                     * -------------------------------------------- */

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


                    currentReceiveIndex =
                        null;

                }
            );


            /* ==========================================================
             * VIEW RECEIVE
             * ======================================================== */

            $(document).on(
                'click',
                '.viewReceiveBtn',
                function () {

                    const fileUrl =
                        $(this).data('file');


                    if (!fileUrl) {

                        return;

                    }


                    const extension =
                        fileUrl
                            .split('?')[0]
                            .split('.')
                            .pop()
                            .toLowerCase();


                    const iframe =
                        $('#receiveFileViewer');


                    const imageViewer =
                        $('#receiveImageViewer');


                    const image =
                        $('#receiveImage');


                    const fallback =
                        $('#receiveFileFallback');


                    const downloadLink =
                        $('#receiveDownloadLink');


                    /* ----------------------------------------------
                     * Reset
                     * -------------------------------------------- */

                    iframe
                        .attr('src', '')
                        .prop('hidden', true);


                    image
                        .attr('src', '')
                        .prop('hidden', true);


                    imageViewer.prop(
                        'hidden',
                        true
                    );


                    fallback.prop(
                        'hidden',
                        true
                    );


                    downloadLink.attr(
                        'href',
                        fileUrl
                    );


                    /* ----------------------------------------------
                     * IMAGE
                     * -------------------------------------------- */

                    if (
                        [
                            'jpg',
                            'jpeg',
                            'png',
                            'gif',
                            'webp'
                        ].includes(extension)
                    ) {

                        image
                            .attr(
                                'src',
                                fileUrl
                            )
                            .prop(
                                'hidden',
                                false
                            );


                        imageViewer.prop(
                            'hidden',
                            false
                        );

                    }


                    /* ----------------------------------------------
                     * PDF
                     * -------------------------------------------- */

                    else if (
                        extension === 'pdf'
                    ) {

                        iframe
                            .attr(
                                'src',
                                fileUrl
                            )
                            .prop(
                                'hidden',
                                false
                            );

                    }


                    /* ----------------------------------------------
                     * WORD / EXCEL / OTHER
                     * -------------------------------------------- */

                    else {

                        fallback.prop(
                            'hidden',
                            false
                        );

                    }

                }
            );


            /* ==========================================================
             * FORM SUBMIT DEBUG
             * ======================================================== */

            $('#roomAssetForm').on(
                'submit',
                function () {

                    console.log(
                        'Room Asset form submitting...'
                    );

                    console.log(
                        'Receive inputs:',
                        $('.receive-upload-input').length
                    );

                }
            );

        });

    </script>

@endsection

