@extends('layouts.app')

@section('content')
<div class="container-fluid">
    <div class="row justify-content-start">
        {{-- Left menu --}}
        @include('layouts.left-menu')

        {{-- Main content --}}
        <div class="col-lg-10">
            <div class="row pt-2">
                <div class="col ps-4">
                    <div class="d-flex gap-2 me-3">
                         <a href="{{ url()->previous() }}" class="btn btn-sm btn-primary ms-2">
                                    @lang('localizationkeys.Back')
                                </a>
                    </div>

                    <div class="card mt-3" >
                        <div class="card-body text-center">
                            <img src="{{ asset('storage/' . $data['file_path']) }}" class="img-fluid" alt="Certificate Preview">
                        </div>
                        {{-- <div class="card-footer text-center">
                            <a href="{{ asset('storage/' . $data['file_path']) }}" class="btn btn-primary mt-3" download>
                                @lang('localizationkeys.DownloadCertificate')
                            </a>
                        </div> --}}
                    </div>
                </div>
            </div>
        </div>
    </div>
</div>
@endsection