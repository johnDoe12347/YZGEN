@extends('layouts.app')

@section('content')

<div class="container-fluid">
    <div class="row justify-content-start">

        @include('layouts.left-menu')

        <div class="col-xs-12 col-sm-12 col-md-12 col-lg-10 col-xl-10 col-xxl-10">

            <div class="row pt-3">

                <div class="col-md-12">

                    {{-- Page Title --}}
                    <div class="d-flex justify-content-between align-items-center mb-3">

                        <p class="fw-bold mb-0" style="font-size: 20px;">
                            Asset Report
                        </p>

                    </div>


                    {{-- Success Message --}}
                    @if (session()->has('success'))

                    <div class="alert alert-success alert-dismissible fade show" role="alert">

                        {{ session('success') }}

                        <button type="button" class="btn-close" data-bs-dismiss="alert">
                        </button>

                    </div>

                    @endif


                    {{-- Main Report Card --}}
                    <div class="card border-0 shadow-sm" style="border-radius: 10px;">

                        {{-- Filter Body --}}
                        <div class="card-body p-3">

                            <form action="{{ route('assetsreport.index') }}" method="GET" id="assetReportFilter">

                                <div class="row g-2 align-items-end">

                                    {{-- Keep Class --}}
                                    @if (!empty($classId))

                                    <input type="hidden" name="class_id" value="{{ $classId }}">

                                    @endif


                                    {{-- Keep Section --}}
                                    @if (!empty($sectionId))

                                    <input type="hidden" name="section_id" value="{{ $sectionId }}">

                                    @endif


                                    {{-- Search --}}
                                    <div class="col-12 col-md-5 col-lg-4">

                                        <label for="search" class="form-label fw-semibold mb-1">

                                            Search

                                        </label>

                                        <div class="input-group">

                                            <span class="input-group-text bg-white">

                                                <i class="fa-solid fa-magnifying-glass text-secondary"></i>

                                            </span>

                                            <input type="text" name="search" id="search" class="form-control"
                                                placeholder="Asset, header, class, section..."
                                                value="{{ request('search') }}" autocomplete="off">

                                        </div>

                                    </div>


                                    {{-- Date From --}}
                                    <div class="col-12 col-md-3 col-lg-2">

                                        <label for="date_from" class="form-label fw-semibold mb-1">

                                            Purchase Date From

                                        </label>

                                        <input type="date" name="date_from" id="date_from" class="form-control"
                                            value="{{ request('date_from') }}">

                                    </div>


                                    {{-- Date To --}}
                                    <div class="col-12 col-md-3 col-lg-2">

                                        <label for="date_to" class="form-label fw-semibold mb-1">

                                            Purchase Date To

                                        </label>

                                        <input type="date" name="date_to" id="date_to" class="form-control"
                                            value="{{ request('date_to') }}">

                                    </div>


                                    {{-- Buttons --}}
                                    <div class="col-12 col-md-12 col-lg-4">

                                        <div class="d-flex gap-2">

                                            {{-- Filter --}}
                                            <button type="submit" class="btn btn-outline-primary">

                                                <i class="fa-solid fa-magnifying-glass me-1"></i>

                                                Search

                                            </button>


                                            {{-- Reset --}}
                                            <a href="{{ route('assetsreport.index', [
        'class_id' => $classId,
        'section_id' => $sectionId
    ]) }}" class="btn btn-outline-secondary">

                                                <i class="fa-solid fa-rotate-left me-1"></i>

                                                Reset

                                            </a>

                                            <a href="{{ route('assetsreport.export', [
        'class_id' => $classId,
        'section_id' => $sectionId,
        'search' => request('search'),
        'date_from' => request('date_from'),
        'date_to' => request('date_to'),
    ]) }}" class="btn btn-outline-success">

                                                <i class="fa-solid fa-file-excel me-1"></i>

                                                Export Excel

                                            </a>

                                        </div>

                                    </div>

                                </div>

                            </form>

                        </div>


                        {{-- Table --}}
                        <div class="card-body pt-0 px-3 pb-3">

                            {{-- Grand Total --}}
                            @php

                            $grandTotal = $headers->sum(function ($item) {

                            return ($item->asset_cost ?? 0)
                            * ($item->number_of_count ?? 0);

                            });

                            @endphp



                            {{-- Scrollable Table --}}
                            <div class="table-responsive" style="
                                            max-height: 600px;
                                            overflow-y: auto;
                                         ">

                                <table class="table table-bordered table-hover align-middle mb-0">

                                    {{-- Header --}}
                                    <thead class="table-light" style="
                                                        position: sticky;
                                                        top: 0;
                                                        z-index: 2;
                                                   ">

                                        <tr>

                                            <th class="text-center text-nowrap">
                                                #
                                            </th>

                                            <th class="text-nowrap">
                                                Asset Header Name
                                            </th>

                                            <th class="text-nowrap">
                                                Asset Name
                                            </th>

                                            <th class="text-nowrap">
                                                Class
                                            </th>

                                            <th class="text-nowrap">
                                                Section
                                            </th>

                                            <th class="text-nowrap">
                                                Asset Type
                                            </th>

                                            <th class="text-center text-nowrap">
                                                Count
                                            </th>

                                            <th class="text-end text-nowrap">
                                                Cost
                                            </th>

                                            <th class="text-nowrap">
                                                Purchase Date
                                            </th>

                                            <th class="text-nowrap">
                                                Status
                                            </th>

                                            <th class="text-center text-nowrap">
                                                Receive File
                                            </th>

                                            <th class="text-nowrap">
                                                Remarks
                                            </th>


                                        </tr>

                                    </thead>


                                    {{-- Body --}}
                                    <tbody>

                                        @forelse($headers as $index => $item)

                                        <tr>

                                            {{-- # --}}
                                            <td class="text-center">
                                                {{ $index + 1 }}
                                            </td>


                                            {{-- Asset Header Name --}}
                                            <td class="text-nowrap">

                                                {{ $item->header->asset_header_name ?? '-' }}

                                            </td>


                                            {{-- Asset Name --}}
                                            <td class="text-nowrap">

                                                {{ $item->asset->asset_name ?? '-' }}

                                            </td>


                                            {{-- Class --}}
                                            <td class="text-nowrap">

                                                {{ $item->header->class->class_name ?? '-' }}

                                            </td>


                                            {{-- Section --}}
                                            <td class="text-nowrap">

                                                {{ $item->header->section->section_name ?? '-' }}

                                            </td>


                                            {{-- Asset Type --}}
                                            <td class="text-nowrap">

                                                {{ $item->asset->asset_type ?? '-' }}

                                            </td>


                                            {{-- Count --}}
                                            <td class="text-center">

                                                {{ $item->number_of_count ?? 0 }}

                                            </td>


                                            {{-- Cost --}}
                                            <td class="text-end text-nowrap">

                                                {{ number_format($item->asset_cost ?? 0) }}

                                            </td>


                                            {{-- Purchase Date --}}
                                            <td class="text-nowrap">

                                                {{ $item->purchased_date
                                                ? \Carbon\Carbon::parse($item->purchased_date)->format('d/m/Y')
                                                : '-'
                                                                                                                                    }}

                                            </td>


                                            {{-- Status --}}
                                            <td class="text-nowrap">

                                                @if ($item->asset_status)

                                                <span class="badge bg-light text-dark border">
                                                    {{ $item->asset_status }}
                                                </span>

                                                @else

                                                -

                                                @endif

                                            </td>

                                            {{-- Receive File --}}
                                            <td class="text-center">

                                                @if (!empty($item->attached_file_url))

                                                @php
                                                $fileUrl = asset($item->attached_file_url);

                                                $extension = strtolower(
                                                pathinfo($item->attached_file_url, PATHINFO_EXTENSION)
                                                );
                                                @endphp

                                                <button type="button"
                                                    class="btn btn-outline-success btn-sm viewReceiveBtn"
                                                    data-file="{{ $fileUrl }}" data-extension="{{ $extension }}"
                                                    data-bs-toggle="modal" data-bs-target="#viewReceiveModal">
                                                    <i class="fa-solid fa-eye me-1"></i>
                                                    View Receive
                                                </button>

                                                @else

                                                <span class="text-muted">
                                                    <i class="fa-solid fa-paperclip me-1"></i>
                                                    No File
                                                </span>

                                                @endif

                                            </td>


                                            {{-- Remarks --}}
                                            <td>

                                                {{ $item->remarks ?? '-' }}

                                            </td>

                                        </tr>

                                        @empty

                                        <tr>

                                            <td colspan="11" class="text-center text-muted py-4">

                                                <i class="fa-solid fa-box-open fa-2x mb-2 d-block"></i>

                                                @lang('localizationkeys.NoDataFound')

                                            </td>

                                        </tr>

                                        @endforelse

                                    </tbody>

                                </table>
                                <div class="bg-white-10 py-2 px-2" style="width: fit-content; margin-left: auto;">
                                    <h6 class="fw-bold mb-0">
                                        @lang('localizationkeys.TotalCost'):
                                        <span class="text-danger ms-2"> {{ number_format($grandTotal) }}</span>
                                    </h6>
                                </div>
                            </div>

                            <div class="modal fade" id="viewReceiveModal" tabindex="-1"
                                aria-labelledby="viewReceiveModalLabel" aria-hidden="true">

                                <div class="modal-dialog modal-xl modal-dialog-centered">

                                    <div class="modal-content">

                                        {{-- Modal Header --}}
                                        <div class="modal-header">

                                            <h5 class="modal-title" id="viewReceiveModalLabel">

                                                <i class="fa-solid fa-paperclip me-2"></i>

                                                Receive Attachment

                                            </h5>

                                            <button type="button" class="btn-close" data-bs-dismiss="modal">
                                            </button>

                                        </div>

                                        {{-- Modal Body --}}
                                        <div class="modal-body text-center">

                                            {{-- PDF / Browser Preview --}}
                                            <iframe id="receiveFileViewer" src="" style="
                                                width: 100%;
                                                height: 600px;
                                                border: none;
                                            " hidden>
                                            </iframe>

                                            {{-- Image Preview --}}
                                            <div id="receiveImageViewer" hidden>

                                                <img id="receiveImage" src="" class="img-fluid rounded" style="
                                                    max-height: 600px;
                                                    max-width: 100%;
                                                ">

                                            </div>


                                            {{-- Fallback --}}
                                            <div id="receiveFileFallback" hidden>

                                                <div class="py-5">

                                                    <i class="fa-solid fa-file fa-4x text-secondary mb-3"></i>

                                                    <p class="mb-3">
                                                        This file cannot be previewed directly.
                                                    </p>

                                                    <a id="receiveDownloadLink" href="#" target="_blank"
                                                        class="btn btn-primary">

                                                        <i class="fa-solid fa-download me-1"></i>

                                                        Open / Download File

                                                    </a>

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

    </div>
</div>

<script>
$(document).ready(function() {

    $(document).on('click', '.viewReceiveBtn', function() {

        const fileUrl =
            $(this).data('file');

        const extension =
            String($(this).data('extension'))
            .toLowerCase();

        if (!fileUrl) {
            return;
        }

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


        iframe
            .attr('src', '')
            .prop('hidden', true);

        image
            .attr('src', '')
            .prop('hidden', true);

        imageViewer
            .prop('hidden', true);

        fallback
            .prop('hidden', true);

        downloadLink
            .attr('href', fileUrl);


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
                .attr('src', fileUrl)
                .prop('hidden', false);

            imageViewer
                .prop('hidden', false);

            return;
        }

        if (extension === 'pdf') {

            iframe
                .attr('src', fileUrl)
                .prop('hidden', false);

            return;
        }


        fallback
            .prop('hidden', false);

    });


    $('#viewReceiveModal').on(
        'hidden.bs.modal',
        function() {

            $('#receiveFileViewer')
                .attr('src', '')
                .prop('hidden', true);

            $('#receiveImage')
                .attr('src', '')
                .prop('hidden', true);

            $('#receiveImageViewer')
                .prop('hidden', true);

            $('#receiveFileFallback')
                .prop('hidden', true);

        }
    );

});
</script>

@endsection