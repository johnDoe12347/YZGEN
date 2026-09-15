@extends('layouts.app')

@section('content')
<div class="container-fluid">
    <div class="row justify-content-start">
        @include('layouts.left-menu')
        <div class="col-xs-11 col-sm-11 col-md-11 col-lg-10 col-xl-10 col-xxl-10">
            <div class="row pt-2">
                @if(session('excelErrors'))
                    <div class="alert alert-danger">
                        <ul class="mb-0">
                            @foreach(session('excelErrors') as $error)
                                <li>{{ $error }}</li>
                            @endforeach
                        </ul>
                    </div>
                @endif
                @if (session('success'))
                    <div class="alert alert-success alert-dismissible fade show" role="alert">
                        {{ session('success') }}
                        <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
                    </div>
                @endif
                <div class="col ps-4">
                    <p class="fw-bold" style="font-size: 20px;">
                        <i></i>@lang('localizationkeys.StudentDataMigrationTitle')
                    </p>
                </div>
            </div>
            {{-- Action Buttons --}}
            <div class="row mb-4 ps-4">
                <div class="col">
                    <p class="text-danger fw-bold">@lang('localizationkeys.StudentDataMigrationNote')</p>
                    <!-- Download Template -->
                    <a href="{{ route('student.datamigration.download') }}" class="btn btn-success me-2">
                        <i class="bi bi-file-earmark-excel"></i> @lang('localizationkeys.DownloadTemplate')
                    </a>

                    <!-- Import Excel -->
                    <form id="importForm" action="{{ route('student.datamigration.import') }}" method="POST"
                        enctype="multipart/form-data" class="d-inline">
                        @csrf

                        <input type="file" id="importFile" name="import_file" class="form-control d-inline-block w-auto"
                            accept=".xlsx,.xls,.csv">
                        @canWrite
                        <button type="button" class="btn btn-primary ms-2" id="openImportBtn">
                            <i class="bi bi-upload"></i>
                            @lang('localizationkeys.ImportExcel')
                        </button>
                        @endcanWrite
                    </form>
                </div>
            </div>

            @include('layouts.footer')
        </div>
    </div>
</div>
{{-- File Required Modal --}}
<div class="modal fade" id="fileRequiredModal" tabindex="-1" aria-hidden="true">
    <div class="modal-dialog modal-dialog-centered">
        <div class="modal-content">

            <div class="modal-header">
                <h5 class="modal-title">
                    @lang('localizationkeys.Warning')
                </h5>
                <button type="button" class="btn-close" data-bs-dismiss="modal"></button>
            </div>

            <div class="modal-body">
                @lang('localizationkeys.PleaseSelectFile')
            </div>

            <div class="modal-footer">
                <button type="button" class="btn btn-primary" data-bs-dismiss="modal">
                    @lang('localizationkeys.ConfirmYes')
                </button>
            </div>

        </div>
    </div>
</div>

{{-- Import Confirmation Modal --}}
<div class="modal fade" id="importConfirmModal" tabindex="-1" aria-hidden="true">
    <div class="modal-dialog modal-dialog-centered">
        <div class="modal-content">

            <div class="modal-header">
                <h5 class="modal-title">
                    @lang('localizationkeys.Confirmation')
                </h5>
                <button type="button" class="btn-close" data-bs-dismiss="modal"></button>
            </div>

            <div class="modal-body">
                @lang('localizationkeys.AreYouSureImportStudents')
            </div>

            <div class="modal-footer">
                <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">
                    @lang('localizationkeys.ConfirmNo')
                </button>

                <button type="button" class="btn btn-danger" id="confirmImportBtn">
                    @lang('localizationkeys.ConfirmYes')
                </button>
            </div>

        </div>
    </div>
</div>

<script>
    document.addEventListener('DOMContentLoaded', function () {

        const fileInput = document.getElementById('importFile');
        const importForm = document.getElementById('importForm');

        const openImportBtn = document.getElementById('openImportBtn');
        const confirmImportBtn = document.getElementById('confirmImportBtn');

        const fileModal = new bootstrap.Modal(
            document.getElementById('fileRequiredModal')
        );
        const confirmModal = new bootstrap.Modal(
            document.getElementById('importConfirmModal')
        );

        openImportBtn.addEventListener('click', function () {

            // No file selected
            if (!fileInput.files.length) {
                fileModal.show();
                return;
            }
            // File selected → show confirm modal
            confirmModal.show();
        });

        // Submit form after confirmation
        confirmImportBtn.addEventListener('click', function () {
            importForm.submit();
        });

    });
</script>


@endsection