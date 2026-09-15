@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row justify-content-start">
            @include('layouts.left-menu')
            <div class="col-xs-11 col-sm-11 col-md-11 col-lg-10 col-xl-10 col-xxl-10">
                <div class="row pt-2">
                    <div class="col ps-4">
                        <h1 class="display-6 mb-3"><i class="bi bi-file-plus"></i> @lang('localizationkeys.EditExamRule')
                        </h1>

                        @include('session-messages')
                        <div class="row">
                            <div class="col-5 mb-4">
                                <div class="p-3 border bg-light shadow-sm">
                                    <form action="{{route('exam.rule.update')}}" method="POST">
                                        @csrf
                                        <input type="hidden" name="exam_rule_id" value="{{$exam_rule_id}}">
                                        <input type="hidden" name="exam_id" value="{{ $exam_rule->exam_id }}">
                                        <div class="mt-2">
                                            <label for="inputTotalMarks"
                                                class="form-label">@lang('localizationkeys.TotalMark')<sup><i
                                                        class="bi bi-asterisk text-danger"></i></sup></label>
                                            <input type="number" class="form-control" id="inputTotalMarks"
                                                value="{{$exam_rule->total_marks}}" name="total_marks" step="0.01">
                                        </div>
                                        <div class="mt-2">
                                            <label for="inputPassMarks"
                                                class="form-label">@lang('localizationkeys.PassMark')<sup><i
                                                        class="bi bi-asterisk text-danger"></i></sup></label>
                                            <input type="number" class="form-control" id="inputPassMarks"
                                                value="{{$exam_rule->pass_marks}}" name="pass_marks" step="0.01">
                                        </div>
                                        <div class="mt-2">
                                            <label for="inputMarksDistributionNote"
                                                class="form-label">@lang('localizationkeys.MarkNote')<sup><i
                                                        class="bi bi-asterisk text-danger"></i></sup></label>
                                            <input type="text" class="form-control" id="inputMarksDistributionNote"
                                                value="{{$exam_rule->marks_distribution_note}}"
                                                name="marks_distribution_note">
                                        </div>
                                        <button type="submit" class="mt-3 btn btn btn-outline-primary">
                                            @lang('localizationkeys.Update')</button>
                                        <a href="{{ route('exam.list') }}">
                                            <button type="button" class=" mt-3 btn btn-outline-danger">
                                                @lang('localizationkeys.Cancel')
                                            </button>
                                    </form>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                @include('layouts.footer')
            </div>
        </div>
    </div>
@endsection