@extends('layouts.app')

@section('content')

<div class="container-fluid">

    ```
    <div class="row justify-content-start">

        {{-- LEFT MENU --}}
        @include('layouts.left-menu')


        {{-- MAIN CONTENT --}}
        <div class="col-xs-12 col-sm-12 col-md-12 col-lg-10 col-xl-10 col-xxl-10">

            <div class="row">

                <div class="col-md-12">

                    {{-- =====================================================
                    EXPENSE HEADER INFORMATION
                ====================================================== --}}

                    <div class="row">

                        <div class="col col-md-8">

                            <p class="my-2 text-secondary fw-bold" style="font-size: 12px">

                                Expense Name:

                                <span style="
                                    color:#000;
                                    font-weight:initial;
                                    font-size:12px;
                                ">

                                    {{ $expense->expense_header_name }}

                                </span>

                            </p>


                            <p class="my-2 text-secondary fw-bold" style="font-size: 12px">

                                Description:

                                <span style="
                                    color:#000;
                                    font-weight:initial;
                                    font-size:12px;
                                ">

                                    {{ $expense->expense_header_description ?? '-' }}

                                </span>

                            </p>


                            <p class="my-2 text-secondary fw-bold" style="font-size: 12px">

                                Expense Date:

                                <span style="
                                    color:#000;
                                    font-weight:initial;
                                    font-size:12px;
                                ">

                                    {{ $expense->expensed_at
                                    ? \Carbon\Carbon::parse($expense->expensed_at)->format('d/m/Y')
                                    : '-'
                                }}

                                </span>

                            </p>


                            <p class="my-2 text-secondary fw-bold" style="font-size: 12px">

                                Notes:

                                <span style="
                                    color:#000;
                                    font-weight:initial;
                                    font-size:12px;
                                ">

                                    {{ $expense->notes ?? '-' }}

                                </span>

                            </p>

                        </div>


                        {{-- BACK BUTTON --}}

                        <div class="col col-md-4 text-end mt-5">

                            <a href="{{ route('expenses.index') }}" class="btn btn-outline-primary btn-sm">

                                <i class="fa-solid fa-arrow-left me-1"></i>

                                Back To List

                            </a>

                        </div>

                    </div>


                    {{-- =====================================================
                    TOTAL COST
                ====================================================== --}}

                    @php

                    $totalCost = $expense->expenseItems->sum(function ($item) {

                    return
                    ($item->expense_cost_amount ?? 0)
                    * ($item->count ?? 1);

                    });

                    @endphp


                    {{-- =====================================================
                    EXPENSE ITEMS TABLE
                ====================================================== --}}

                    <div class="mb-2 mt-2 bg-white-10 p-4" style="
                        border-radius:10px;
                        overflow:auto;
                    ">

                        <table class="table table-bordered table-hover bg-white-10 table-responsive">

                            <thead class="table-light">

                                <tr>

                                    <th>
                                        No.
                                    </th>

                                    <th>
                                        Expense Type
                                    </th>

                                    <th>
                                        Count
                                    </th>

                                    <th>
                                        Cost
                                    </th>

                                    <th>
                                        Total
                                    </th>

                                    <th>
                                        Notes
                                    </th>

                                    <th>
                                        Attachment
                                    </th>

                                </tr>

                            </thead>


                            <tbody>

                                @forelse ($expense->expenseItems as $index => $item)

                                <tr>

                                    {{-- NO --}}

                                    <td>

                                        {{ $index + 1 }}

                                    </td>


                                    {{-- EXPENSE TYPE --}}

                                    <td>

                                        {{ $item->expenseType->expense_type_name ?? 'N/A' }}

                                    </td>


                                    {{-- COUNT --}}

                                    <td>

                                        {{ $item->count ?? 1 }}

                                    </td>


                                    {{-- COST --}}

                                    <td>

                                        {{ number_format(
                                            $item->expense_cost_amount ?? 0,
                                            2
                                        ) }}

                                    </td>


                                    {{-- TOTAL --}}

                                    <td>

                                        {{ number_format(
                                            ($item->expense_cost_amount ?? 0)
                                            * ($item->count ?? 1),
                                            2
                                        ) }}

                                    </td>


                                    {{-- NOTES --}}

                                    <td>

                                        {{ $item->notes ?? '-' }}

                                    </td>


                                    {{-- ATTACHMENT --}}

                                    <td>

                                        @if (!empty($item->attached_file_url))

                                        @php

                                        $filePath =
                                        $item->attached_file_url;

                                        $fileUrl =
                                        asset($filePath);

                                        $extension =
                                        strtolower(
                                        pathinfo(
                                        $filePath,
                                        PATHINFO_EXTENSION
                                        )
                                        );

                                        $fileName =
                                        basename($filePath);

                                        @endphp


                                        <button type="button" class="btn btn-outline-primary btn-sm viewAttachmentBtn"
                                            data-file="{{ $fileUrl }}" data-extension="{{ $extension }}"
                                            data-filename="{{ $fileName }}" data-bs-toggle="modal"
                                            data-bs-target="#attachmentModal">

                                            <i class="fa-solid fa-eye me-1"></i>

                                            View

                                        </button>

                                        @else

                                        <span class="text-muted">

                                            No File

                                        </span>

                                        @endif

                                    </td>

                                </tr>

                                @empty

                                <tr>

                                    <td colspan="7" class="text-center">

                                        No Data Found

                                    </td>

                                </tr>

                                @endforelse

                            </tbody>

                        </table>


                        {{-- =================================================
                        TOTAL COST
                    ================================================== --}}

                        <div class="d-flex" style="width:100%;">

                            <div class="bg-white-10 py-2 px-2" style="
                                width:fit-content;
                                margin-left:auto;
                            ">

                                <h6 class="fw-bold mb-0">

                                    Total Cost:

                                    <span class="text-danger ms-2">

                                        {{ number_format($totalCost, 2) }}

                                    </span>

                                </h6>

                            </div>

                        </div>

                    </div>

                </div>

            </div>

        </div>

    </div>
    ```

</div>

{{-- ===============================================================
ATTACHMENT VIEW MODAL
================================================================ --}}

<div class="modal fade" id="attachmentModal" tabindex="-1" aria-labelledby="attachmentModalLabel" aria-hidden="true">

    ```
    <div class="modal-dialog modal-xl modal-dialog-centered">

        <div class="modal-content">


            {{-- HEADER --}}

            <div class="modal-header">

                <h5 class="modal-title" id="attachmentModalLabel">

                    <i class="fa-solid fa-paperclip me-2"></i>

                    Expense Attachment

                </h5>


                <button type="button" class="btn-close" data-bs-dismiss="modal">
                </button>

            </div>


            {{-- BODY --}}

            <div class="modal-body text-center">


                {{-- FILE NAME --}}

                <div id="attachmentFileInfo" class="alert alert-light border text-start" style="display:none;">

                    <strong>
                        File:
                    </strong>

                    <span id="attachmentFileName"></span>

                </div>


                {{-- PDF --}}

                <iframe id="attachmentPdfPreview" src="" style="
                    width:100%;
                    height:600px;
                    display:none;
                    border:1px solid #ddd;
                ">
                </iframe>


                {{-- IMAGE --}}

                <div id="attachmentImageContainer" style="display:none;">

                    <img id="attachmentImagePreview" src="" alt="Expense Attachment" class="img-fluid rounded" style="
                        max-width:100%;
                        max-height:600px;
                        object-fit:contain;
                    ">

                </div>


                {{-- OTHER FILE --}}

                <div id="attachmentOtherPreview" style="display:none;">

                    <i class="fa-solid fa-file fa-4x text-secondary mb-3">
                    </i>


                    <div>

                        <strong id="attachmentOtherFileName"></strong>

                    </div>


                    <a href="#" id="attachmentDownloadLink" class="btn btn-primary mt-3" target="_blank">

                        <i class="fa-solid fa-download me-1"></i>

                        Open / Download File

                    </a>

                </div>


                {{-- NO FILE --}}

                <div id="attachmentNoFile" class="text-center text-muted" style="display:none;">

                    No attachment available.

                </div>

            </div>


            {{-- FOOTER --}}

            <div class="modal-footer">

                <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">

                    Close

                </button>

            </div>

        </div>

    </div>

</div>

<script>
$(document).ready(function() {


    $(document).on(
        'click',
        '.viewAttachmentBtn',
        function() {

            const fileUrl =
                $(this).data('file');


            const extension =
                String(
                    $(this).data('extension')
                ).toLowerCase();


            const fileName =
                $(this).data('filename');


            showAttachmentPreview(
                fileUrl,
                extension,
                fileName
            );

        }
    );


    function showAttachmentPreview(
        fileUrl,
        extension,
        fileName
    ) {

        $('#attachmentPdfPreview')
            .attr('src', '')
            .hide();


        $('#attachmentImagePreview')
            .attr('src', '')
            .hide();


        $('#attachmentImageContainer')
            .hide();


        $('#attachmentOtherPreview')
            .hide();


        $('#attachmentNoFile')
            .hide();


        $('#attachmentFileInfo')
            .hide();


        $('#attachmentOpenFile')
            .attr('href', '#')
            .hide();


        $('#attachmentDownloadLink')
            .attr('href', '#');


        if (!fileUrl) {

            $('#attachmentNoFile')
                .show();

            return;

        }


        $('#attachmentFileName')
            .text(
                fileName || 'Attachment'
            );


        $('#attachmentFileInfo')
            .show();


        $('#attachmentOpenFile')
            .attr(
                'href',
                fileUrl
            )
            .show();

        if (
            [
                'jpg',
                'jpeg',
                'png',
                'gif',
                'webp'
            ].includes(extension)
        ) {

            $('#attachmentImagePreview')
                .attr(
                    'src',
                    fileUrl
                )
                .show();


            $('#attachmentImageContainer')
                .show();


            return;

        }

        if (extension === 'pdf') {

            $('#attachmentPdfPreview')
                .attr(
                    'src',
                    fileUrl
                )
                .show();


            return;

        }

        $('#attachmentOtherFileName')
            .text(
                fileName || 'Attachment'
            );


        $('#attachmentDownloadLink')
            .attr(
                'href',
                fileUrl
            );


        $('#attachmentOtherPreview')
            .show();

    }

    $('#attachmentModal').on(
        'hidden.bs.modal',
        function() {

            $('#attachmentPdfPreview')
                .attr('src', '')
                .hide();


            $('#attachmentImagePreview')
                .attr('src', '')
                .hide();


            $('#attachmentImageContainer')
                .hide();


            $('#attachmentOtherPreview')
                .hide();


            $('#attachmentNoFile')
                .hide();


            $('#attachmentFileInfo')
                .hide();


            $('#attachmentOpenFile')
                .attr('href', '#')
                .hide();


            $('#attachmentDownloadLink')
                .attr('href', '#');

        }
    );

});
</script>

@endsection