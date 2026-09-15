@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row justify-content-start">
            @include('layouts.left-menu')
            <div class="col-xs-12 col-sm-12 col-md-12 col-lg-10 col-xl-10 col-xxl-10">
                <div class="row pt-2 mx-auto">
                    <div class="col ps-0 ps-lg-4">
                        <p class="display-6 my-2 fw-bold" style="font-size: 20px">
                            <i class="bi bi-journal-medical"></i> @lang('localizationkeys.Syllabus')
                            </h1>
                        <div class="mb-4 mt-4">
                            <div class="p-3 mt-3 bg-white border shadow-sm">
                                <table class="table">
                                    <thead>
                                        <tr>
                                            <th scope="col">@lang('localizationkeys.SyllabusName')</th>
                                            <th scope="col">@lang('localizationkeys.Actions')</th>
                                        </tr>
                                    </thead>
                                    <tbody>
                                        @foreach ($syllabi as $syllabus)
                                            <tr>
                                                <td>{{$syllabus->syllabus_name}}</td>
                                                <td>
                                                    <div class="btn-group" role="group">
                                                        <a href="{{asset('storage/' . $syllabus->syllabus_file_path)}}"
                                                            role="button" class="btn btn-sm btn-outline-primary"><i
                                                                class="bi bi-download"></i>
                                                            @lang('localizationkeys.Download')</a>
                                                    </div>
                                                </td>
                                            </tr>
                                        @endforeach
                                    </tbody>
                                </table>
                            </div>
                        </div>
                    </div>
                </div>
                @include('layouts.footer')
            </div>
        </div>
    </div>
@endsection