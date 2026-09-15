@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row justify-content-start">
            @include('layouts.left-menu')
            <div class="col-xs-12 col-sm-12 col-md-12 col-lg-10 col-xl-10 col-xxl-10">
                <h4 class="my-4">@lang('localizationkeys.EditMarks')</h4>

                @if ($errors->any())
                    <div class="alert alert-danger">
                        <ul class="mb-0">
                            @foreach ($errors->all() as $error)
                                <li>{{ $error }}</li>
                            @endforeach
                        </ul>
                    </div>
                @endif
                <div class="mb-2 mt-2 bg-white-10 p-4 " style="border-radius: 10px">

                    <form action="{{ route('marks.update', $mark->id) }}" method="POST" class="row">
                        @csrf
                        @method('PUT')

                        <div class="mb-3 col-md-6">
                            <label class="form-label">@lang('localizationkeys.StudentId')</label>
                            <input type="text" class="form-control" value="{{ $mark->promotion->id_card_number ?? 'N/A' }}"
                                disabled>
                        </div>
                        <div class="mb-3 col-md-6">
                            <label class="form-label">@lang('localizationkeys.Student')</label>
                            <input type="text" class="form-control" value="{{ $mark->student->first_name ?? 'N/A' }}"
                                disabled>
                        </div>
                        <div class="mb-3 col-md-6">
                            <label class="form-label">@lang('localizationkeys.Grade')</label>
                            <input type="text" class="form-control" value="{{ $mark->schoolClass->class_name ?? 'N/A' }}"
                                disabled>
                        </div>
                        <div class="mb-3 col-md-6">
                            <label class="form-label">@lang('localizationkeys.Subjects')</label>
                            <input type="text" class="form-control" value="{{ $mark->exam->course->course_name ?? 'N/A' }}"
                                disabled>
                        </div>

                        <div class="mb-3 col-md-6">
                            <label for="marks" class="form-label">@lang('localizationkeys.Marks')</label>
                            <input type="number" name="marks" id="marks" class="form-control" value="{{ $mark->marks }}"
                                min="0" max="100" required>
                        </div>
                        <div>
                            <button type="submit" class="btn btn-primary ">@lang('localizationkeys.Update')</button>
                            <a href="{{ route('marks.view') }}"
                                class="btn btn-secondary ">@lang('localizationkeys.Cancel')</a>
                        </div>
                    </form>
                </div>
            </div>
        </div>
    </div>
@endsection