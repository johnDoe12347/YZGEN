@extends('layouts.app')

@section('content')

<div class="container-fluid">

    <div class="row justify-content-start">

        {{-- =====================================================
            LEFT MENU
        ====================================================== --}}
        @include('layouts.left-menu')


        {{-- =====================================================
            MAIN CONTENT
        ====================================================== --}}
        <div class="col-xs-12 col-sm-12 col-md-12 col-lg-10 col-xl-10 col-xxl-10">

            <div class="row pt-3">

                <div class="col-md-12">


                    {{-- =====================================================
                        PAGE TITLE
                    ====================================================== --}}
                    <div class="d-flex justify-content-between align-items-center mb-3">

                        <p class="fw-bold mb-0" style="font-size:20px;">
                            Expense Report
                        </p>

                    </div>


                    {{-- =====================================================
                        SUCCESS MESSAGE
                    ====================================================== --}}
                    @if (session()->has('success'))

                    <div class="alert alert-success alert-dismissible fade show" role="alert">

                        {{ session('success') }}

                        <button type="button" class="btn-close" data-bs-dismiss="alert"></button>

                    </div>

                    @endif


                    {{-- =====================================================
                        ERROR MESSAGE
                    ====================================================== --}}
                    @if (session()->has('error'))

                    <div class="alert alert-danger alert-dismissible fade show" role="alert">

                        {{ session('error') }}

                        <button type="button" class="btn-close" data-bs-dismiss="alert"></button>

                    </div>

                    @endif


                    {{-- =====================================================
                        MAIN CARD
                    ====================================================== --}}
                    <div class="card border-0 shadow-sm" style="border-radius:10px;">


                        {{-- =================================================
                            FILTER
                        ================================================== --}}
                        <div class="card-body p-3">

                            <form action="{{ route('expensesreport.index') }}" method="GET">

                                <div class="row g-2 align-items-end">


                                    {{-- SEARCH --}}
                                    <div class="col-12 col-md-5 col-lg-4">

                                        <label for="search" class="form-label fw-semibold mb-1">
                                            Search
                                        </label>

                                        <div class="input-group">

                                            <span class="input-group-text bg-white">

                                                <i class="fa-solid fa-magnifying-glass text-secondary"></i>

                                            </span>

                                            <input type="text" name="search" id="search" class="form-control"
                                                placeholder="Expense name, description, type..."
                                                value="{{ $search ?? request('search') }}" autocomplete="off">

                                        </div>

                                    </div>


                                    {{-- DATE FROM --}}
                                    <div class="col-12 col-md-3 col-lg-2">

                                        <label for="date_from" class="form-label fw-semibold mb-1">
                                            From Date
                                        </label>

                                        <input type="date" name="date_from" id="date_from" class="form-control"
                                            value="{{ $dateFrom ?? request('date_from') }}">

                                    </div>


                                    {{-- DATE TO --}}
                                    <div class="col-12 col-md-3 col-lg-2">

                                        <label for="date_to" class="form-label fw-semibold mb-1">
                                            To Date
                                        </label>

                                        <input type="date" name="date_to" id="date_to" class="form-control"
                                            value="{{ $dateTo ?? request('date_to') }}">

                                    </div>


                                    {{-- BUTTONS --}}
                                    <div class="col-12 col-lg-4">

                                        <div class="d-flex gap-2 flex-wrap">


                                            {{-- SEARCH --}}
                                            <button type="submit" class="btn btn-outline-primary">

                                                <i class="fa-solid fa-magnifying-glass me-1"></i>

                                                Search

                                            </button>


                                            {{-- RESET --}}
                                            <a href="{{ route('expensesreport.index') }}"
                                                class="btn btn-outline-secondary">

                                                <i class="fa-solid fa-rotate-left me-1"></i>

                                                Reset

                                            </a>


                                            {{-- EXPORT --}}
                                            <a href="{{ route('expensesreport.export', [
                                                    'search' => $search ?? request('search'),
                                                    'date_from' => $dateFrom ?? request('date_from'),
                                                    'date_to' => $dateTo ?? request('date_to'),
                                                ]) }}" class="btn btn-outline-success">

                                                <i class="fa-solid fa-file-excel me-1"></i>

                                                Export Excel

                                            </a>

                                        </div>

                                    </div>

                                </div>

                            </form>

                        </div>


                        {{-- =================================================
                            TABLE
                        ================================================== --}}
                        <div class="card-body pt-0 px-3 pb-3">


                            @php

                            /*
                            |-------------------------------------------------
                            | GRAND TOTAL
                            |-------------------------------------------------
                            */
                            $grandTotal = $items->sum(function ($item) {

                            $cost = (float) (
                            $item->expense_cost_amount ?? 0
                            );

                            $count = (int) (
                            $item->count ?? 0
                            );

                            return $cost * $count;

                            });

                            @endphp


                            <div class="table-responsive" style="
                                    max-height:600px;
                                    overflow-y:auto;
                                ">

                                <table class="table table-bordered table-hover align-middle mb-0">


                                    {{-- =================================================
                                        TABLE HEADER
                                    ================================================== --}}
                                    <thead class="table-light" style="
                                            position:sticky;
                                            top:0;
                                            z-index:2;
                                        ">

                                        <tr>

                                            <th class="text-center text-nowrap">
                                                #
                                            </th>

                                            <th class="text-nowrap">
                                                Expense Name
                                            </th>

                                            <th class="text-nowrap">
                                                Expense Type
                                            </th>

                                            <th class="text-center text-nowrap">
                                                Count
                                            </th>

                                            <th class="text-end text-nowrap">
                                                Cost
                                            </th>

                                            <th class="text-end text-nowrap">
                                                Total
                                            </th>

                                            <th class="text-nowrap">
                                                Expense Date
                                            </th>

                                            <!-- <th class="text-center text-nowrap">
                                                Attachment
                                            </th> -->

                                            <th class="text-nowrap">
                                                Notes
                                            </th>

                                        </tr>

                                    </thead>


                                    {{-- =================================================
                                        TABLE BODY
                                    ================================================== --}}
                                    <tbody>

                                        @forelse ($items as $item)

                                        @php

                                        /*
                                        |---------------------------------------------
                                        | Header relationship
                                        |---------------------------------------------
                                        */
                                        $expenseHeader =
                                        $item->expenseHeader;


                                        /*
                                        |---------------------------------------------
                                        | Type relationship
                                        |---------------------------------------------
                                        */
                                        $expenseType =
                                        $item->expenseType;


                                        /*
                                        |---------------------------------------------
                                        | Cost
                                        |---------------------------------------------
                                        */
                                        $cost =
                                        (float) (
                                        $item->expense_cost_amount ?? 0
                                        );


                                        /*
                                        |---------------------------------------------
                                        | Count
                                        |---------------------------------------------
                                        */
                                        $count =
                                        (int) (
                                        $item->count ?? 0
                                        );


                                        /*
                                        |---------------------------------------------
                                        | Total
                                        |---------------------------------------------
                                        */
                                        $total =
                                        $cost * $count;


                                        /*
                                        |---------------------------------------------
                                        | ATTACHMENT PATH
                                        |
                                        | Server:
                                        | /public/upload/expense/file.jpg
                                        |
                                        | Local:
                                        | upload/expense/file.jpg
                                        |---------------------------------------------
                                        */
                                        $filePath = null;
                                        $fileUrl = null;
                                        $extension = null;
                                        $fileName = null;


                                        if (
                                        !empty(
                                        $item->attached_file_url
                                        )
                                        ) {

                                        $filePath =
                                        trim(
                                        $item->attached_file_url,
                                        '/'
                                        );


                                        /*
                                        |-----------------------------------------
                                        | Remove duplicate leading slash
                                        |-----------------------------------------
                                        */
                                        $filePath =
                                        ltrim(
                                        $filePath,
                                        '/'
                                        );


                                        /*
                                        |-----------------------------------------
                                        | IMPORTANT
                                        |
                                        | Keep your requested server logic.
                                        |
                                        | If server:
                                        | /public/upload/expense/file.jpg
                                        |
                                        | If local:
                                        | upload/expense/file.jpg
                                        |-----------------------------------------
                                        */
                                        if (
                                        env('IS_ENABLE_SERVER')
                                        ) {

                                        /*
                                        | Server
                                        */
                                        if (
                                        !str_starts_with(
                                        $filePath,
                                        'public/'
                                        )
                                        ) {

                                        /*
                                        | If old DB record does not contain
                                        | public/, add it.
                                        */
                                        $filePath =
                                        'public/' .
                                        $filePath;
                                        }

                                        } else {

                                        /*
                                        | Local
                                        |
                                        | Remove public/ if an old record
                                        | contains it.
                                        */
                                        if (
                                        str_starts_with(
                                        $filePath,
                                        'public/'
                                        )
                                        ) {

                                        $filePath =
                                        substr(
                                        $filePath,
                                        7
                                        );
                                        }
                                        }


                                        /*
                                        |-----------------------------------------
                                        | Browser URL
                                        |-----------------------------------------
                                        */
                                        $fileUrl =
                                        asset(
                                        $filePath
                                        );


                                        /*
                                        |-----------------------------------------
                                        | Extension
                                        |-----------------------------------------
                                        */
                                        $extension =
                                        strtolower(
                                        pathinfo(
                                        $filePath,
                                        PATHINFO_EXTENSION
                                        )
                                        );


                                        /*
                                        |-----------------------------------------
                                        | Filename
                                        |-----------------------------------------
                                        */
                                        $fileName =
                                        basename(
                                        $filePath
                                        );

                                        }

                                        @endphp


                                        <tr>


                                            {{-- NUMBER --}}
                                            <td class="text-center">

                                                {{ $loop->iteration }}

                                            </td>


                                            {{-- EXPENSE NAME --}}
                                            <td class="text-nowrap">

                                                {{ $expenseHeader?->expense_header_name ?? '-' }}

                                            </td>


                                            {{-- EXPENSE TYPE --}}
                                            <td class="text-nowrap">

                                                {{ $expenseType?->expense_type_name ?? '-' }}

                                            </td>


                                            {{-- COUNT --}}
                                            <td class="text-center">

                                                {{ $count }}

                                            </td>


                                            {{-- COST --}}
                                            <td class="text-end text-nowrap">

                                                {{ number_format($cost, 2) }}

                                            </td>


                                            {{-- TOTAL --}}
                                            <td class="text-end text-nowrap fw-semibold">

                                                {{ number_format($total, 2) }}

                                            </td>


                                            {{-- EXPENSE DATE --}}
                                            <td class="text-nowrap">

                                                @if ($expenseHeader?->expensed_at)

                                                {{ \Carbon\Carbon::parse(
                                                            $expenseHeader->expensed_at
                                                        )->format('d/m/Y') }}

                                                @else

                                                -

                                                @endif

                                            </td>


                                            {{-- =================================================
                                                    ATTACHMENT
                                                ================================================== --}}
                                            <!-- <td class="text-center">

                                                @if ($fileUrl)

                                                <button type="button"
                                                    class="btn btn-outline-success btn-sm viewExpenseFileBtn"
                                                    data-file="{{ $fileUrl }}" data-extension="{{ $extension }}"
                                                    data-filename="{{ $fileName }}" data-bs-toggle="modal"
                                                    data-bs-target="#viewExpenseFileModal">

                                                    <i class="fa-solid fa-eye me-1"></i>

                                                    View File

                                                </button>

                                                @else

                                                <span class="text-muted">

                                                    <i class="fa-solid fa-paperclip me-1"></i>

                                                    No File

                                                </span>

                                                @endif

                                            </td> -->


                                            {{-- NOTES --}}
                                            <td>

                                                {{ $item->notes ?? '-' }}

                                            </td>


                                        </tr>


                                        @empty

                                        <tr>

                                            <td colspan="9" class="text-center text-muted py-5">

                                                <i class="fa-solid fa-receipt fa-2x mb-2 d-block"></i>


                                                @if (
                                                request('search') ||
                                                request('date_from') ||
                                                request('date_to')
                                                )

                                                No expenses found for the selected filters.

                                                @else

                                                @lang('localizationkeys.NoDataFound')

                                                @endif

                                            </td>

                                        </tr>

                                        @endforelse

                                    </tbody>

                                </table>


                                {{-- =================================================
                                    GRAND TOTAL
                                ================================================== --}}
                                <div class="py-3 px-2" style="
                                        width:fit-content;
                                        margin-left:auto;
                                    ">

                                    <h6 class="fw-bold mb-0">

                                        Total Cost:

                                        <span class="text-danger ms-2">

                                            {{ number_format(
                                                $grandTotal,
                                                2
                                            ) }}

                                        </span>

                                    </h6>

                                </div>


                            </div>


                            {{-- =====================================================
                                ATTACHMENT VIEW MODAL
                            ====================================================== --}}
                            <div class="modal fade" id="viewExpenseFileModal" tabindex="-1"
                                aria-labelledby="viewExpenseFileModalLabel" aria-hidden="true">

                                <div class="modal-dialog modal-xl modal-dialog-centered">

                                    <div class="modal-content">


                                        {{-- =================================================
                                            MODAL HEADER
                                        ================================================== --}}
                                        <div class="modal-header">

                                            <h5 class="modal-title" id="viewExpenseFileModalLabel">

                                                <i class="fa-solid fa-paperclip me-2"></i>

                                                Expense Attachment

                                            </h5>


                                            <button type="button" class="btn-close" data-bs-dismiss="modal"
                                                aria-label="Close"></button>

                                        </div>


                                        {{-- =================================================
                                            MODAL BODY
                                        ================================================== --}}
                                        <div class="modal-body">


                                            {{-- FILE INFORMATION --}}
                                            <div id="expenseFileInfo" class="alert alert-light border"
                                                style="display:none;">

                                                <strong>
                                                    File:
                                                </strong>

                                                <span id="expenseFileName"></span>

                                            </div>


                                            {{-- =================================================
                                                IMAGE VIEWER
                                            ================================================== --}}
                                            <div id="expenseImageViewer" class="text-center" style="display:none;">

                                                <img id="expenseImage" src="" class="img-fluid rounded border" style="
                                                        max-height:600px;
                                                        max-width:100%;
                                                        object-fit:contain;
                                                    " alt="Expense Attachment">

                                                <div id="expenseImageError" class="alert alert-danger mt-3"
                                                    style="display:none;">

                                                    <i class="fa-solid fa-triangle-exclamation me-1"></i>

                                                    Unable to display this image.

                                                </div>

                                            </div>


                                            {{-- =================================================
                                                PDF VIEWER
                                            ================================================== --}}
                                            <div id="expensePdfViewer" style="display:none;">

                                                <iframe id="expenseFileViewer" src="" title="Expense PDF" style="
                                                        width:100%;
                                                        height:600px;
                                                        border:none;
                                                    "></iframe>

                                            </div>


                                            {{-- =================================================
                                                FALLBACK
                                            ================================================== --}}
                                            <div id="expenseFileFallback" class="text-center" style="display:none;">

                                                <div class="py-5">

                                                    <i class="fa-solid fa-file fa-4x text-secondary mb-3"></i>

                                                    <p class="mb-3">

                                                        This file cannot be previewed directly.

                                                    </p>

                                                    <a id="expenseDownloadLink" href="#" target="_blank"
                                                        rel="noopener noreferrer" class="btn btn-primary">

                                                        <i class="fa-solid fa-download me-1"></i>

                                                        Open / Download File

                                                    </a>

                                                </div>

                                            </div>

                                        </div>


                                        {{-- =================================================
                                            MODAL FOOTER
                                        ================================================== --}}
                                        <div class="modal-footer">


                                            <a id="expenseOpenFile" href="#" target="_blank" rel="noopener noreferrer"
                                                class="btn btn-primary" style="display:none;">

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


                        </div>

                    </div>

                </div>

            </div>

        </div>

    </div>

</div>

@endsection


{{-- ===============================================================
    JAVASCRIPT
================================================================ --}}

@push('scripts')

<script>
$(document).ready(function() {

    /*
    |--------------------------------------------------------------------------
    | VIEW EXPENSE FILE
    |--------------------------------------------------------------------------
    */

    $(document).on(
        'click',
        '.viewExpenseFileBtn',
        function() {

            const fileUrl =
                $(this).attr('data-file');

            const extension =
                String(
                    $(this).attr('data-extension') || ''
                ).toLowerCase();

            const fileName =
                $(this).attr('data-filename') ||
                'Attachment';


            console.log(
                '===================================='
            );

            console.log(
                'Expense File URL:',
                fileUrl
            );

            console.log(
                'Expense File Extension:',
                extension
            );

            console.log(
                'Expense File Name:',
                fileName
            );

            console.log(
                '===================================='
            );


            if (!fileUrl) {

                console.error(
                    'Expense attachment URL is empty.'
                );

                return;

            }


            /*
            |--------------------------------------------------------------------------
            | ELEMENTS
            |--------------------------------------------------------------------------
            */

            const imageViewer =
                $('#expenseImageViewer');

            const image =
                $('#expenseImage');

            const imageError =
                $('#expenseImageError');

            const pdfViewer =
                $('#expensePdfViewer');

            const iframe =
                $('#expenseFileViewer');

            const fallback =
                $('#expenseFileFallback');

            const fileInfo =
                $('#expenseFileInfo');

            const openFile =
                $('#expenseOpenFile');

            const downloadLink =
                $('#expenseDownloadLink');


            /*
            |--------------------------------------------------------------------------
            | RESET
            |--------------------------------------------------------------------------
            */

            imageViewer.hide();

            imageError.hide();

            image
                .off('load')
                .off('error')
                .attr('src', '')
                .hide();


            pdfViewer.hide();

            iframe.attr(
                'src',
                ''
            );


            fallback.hide();


            fileInfo.hide();


            openFile
                .attr(
                    'href',
                    '#'
                )
                .hide();


            downloadLink.attr(
                'href',
                '#'
            );


            /*
            |--------------------------------------------------------------------------
            | FILE INFORMATION
            |--------------------------------------------------------------------------
            */

            $('#expenseFileName')
                .text(fileName);

            fileInfo.show();


            /*
            |--------------------------------------------------------------------------
            | OPEN FILE
            |--------------------------------------------------------------------------
            */

            openFile
                .attr(
                    'href',
                    fileUrl
                )
                .show();


            downloadLink
                .attr(
                    'href',
                    fileUrl
                );


            /*
            |--------------------------------------------------------------------------
            | IMAGE
            |--------------------------------------------------------------------------
            */

            const imageExtensions = [
                'jpg',
                'jpeg',
                'png',
                'gif',
                'webp',
                'bmp',
                'svg'
            ];


            if (
                imageExtensions.includes(
                    extension
                )
            ) {

                imageViewer.show();


                image
                    .off('load')
                    .off('error');


                image.on(
                    'load',
                    function() {

                        console.log(
                            'Image loaded successfully:',
                            this.src
                        );

                        imageError.hide();

                        $(this).show();

                    }
                );


                image.on(
                    'error',
                    function() {

                        console.error(
                            'Image failed to load:',
                            this.src
                        );

                        imageError.show();

                    }
                );


                image.attr(
                    'src',
                    fileUrl
                );

                return;
            }


            /*
            |--------------------------------------------------------------------------
            | PDF
            |--------------------------------------------------------------------------
            */

            if (
                extension === 'pdf'
            ) {

                iframe.attr(
                    'src',
                    fileUrl
                );

                pdfViewer.show();

                return;
            }


            /*
            |--------------------------------------------------------------------------
            | OTHER FILES
            |--------------------------------------------------------------------------
            */

            fallback.show();

        }
    );


    /*
    |--------------------------------------------------------------------------
    | CLEAR MODAL WHEN CLOSED
    |--------------------------------------------------------------------------
    */

    $('#viewExpenseFileModal').on(
        'hidden.bs.modal',
        function() {

            $('#expenseImageViewer')
                .hide();


            $('#expenseImageError')
                .hide();


            $('#expenseImage')
                .off('load')
                .off('error')
                .attr(
                    'src',
                    ''
                )
                .hide();


            $('#expensePdfViewer')
                .hide();


            $('#expenseFileViewer')
                .attr(
                    'src',
                    ''
                );


            $('#expenseFileFallback')
                .hide();


            $('#expenseFileInfo')
                .hide();


            $('#expenseOpenFile')
                .attr(
                    'href',
                    '#'
                )
                .hide();


            $('#expenseDownloadLink')
                .attr(
                    'href',
                    '#'
                );

        }
    );

});
</script>

@endpush