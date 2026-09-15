@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row justify-content-start">
            @include('layouts.left-menu')
            <div class="col-xs-11 col-sm-11 col-md-11 col-lg-10 col-xl-10 col-xxl-10">
                <div class="row pt-2">
                    @if(session('error'))
<div class="alert alert-danger">
    {!! session('error') !!}
</div>
@endif

@if(session('success'))
<div class="alert alert-success">
    {{ session('success') }}
</div>
@endif

@if(session('import_errors'))
<div class="alert alert-danger">
    <strong>Errors found during import:</strong>
    <ul>
        @foreach(session('import_errors') as $err)
            <li>{{ $err }}</li>
        @endforeach
    </ul>
</div>
@endif
                    <div class="col ps-4">
                        <h1 class="display-6 mb-3">
                            <i class="bi bi-journal-medical"></i> Student Data Migration
                        </h1>
                    </div>
                </div>

                {{-- Action Buttons --}}
                <div class="row mb-4 ps-4">
                    <div class="col">
                        <p class="text-danger fw-bold">🚨 @lang('localizationkeys.StudentDataMigrationNote')</p>
                        <!-- Download Template -->
                        <a href="{{ route('student.datamigration.download') }}" class="btn btn-success me-2">
                            <i class="bi bi-file-earmark-excel"></i> Download Template
                        </a>

                        <!-- Import Excel -->
                        <form action="{{ route('student.datamigration.import') }}" method="POST"
                            enctype="multipart/form-data" class="d-inline">
                            @csrf
                            <input type="file" name="import_file" class="form-control d-inline-block w-auto" required>
                            <button type="submit" class="btn btn-primary ms-2"
                                onclick="return confirm('Are you sure you want to import those students data?')">
                                <i class="bi bi-upload"></i> Import Excel
                            </button>
                        </form>
                    </div>
                </div>

                @include('layouts.footer')
            </div>
        </div>
    </div>
@endsection