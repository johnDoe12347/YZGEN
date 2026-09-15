@extends('layouts.app')

@section('content')
<div class="container-fluid">
    <div class="row">
        {{-- Left menu --}}
        @include('layouts.left-menu')

        {{-- Main content --}}
        <div class="col mt-3">
            <div class="d-flex justify-content-between align-items-center mb-3">
                <h2>@lang('localizationkeys.PaymentDetails')</h2>
                <a href="{{ route('schoolfeespayment.print', ['id' => $payment->id]) }}" 
                   class="btn btn-outline-dark" target="_blank">
                    @lang('localizationkeys.Print')
                </a>
            </div>

            {{-- Payment details card --}}
            <div class="card">
                <div class="card-body">
                    <table class="table table-borderless text-start mb-0">
                        <tbody>
                            @if(isset($payment->student))
                            <tr>
                                <th style="width: 35%;">@lang('localizationkeys.StudentId')</th>
                                <td>= {{ $payment->promotion->id_card_number }}</td>
                            </tr>
                            @endif
                            @if(isset($payment->student))
                            <tr>
                                <th style="width: 35%;">@lang('localizationkeys.StudentName')</th>
                                <td>= {{ $payment->student->last_name }}</td>
                            </tr>
                            @endif

                            @if(isset($payment->class))
                            <tr>
                                <th>@lang('localizationkeys.Grade')</th>
                                <td>= {{ $payment->class->class_name }}</td>
                            </tr>
                            @endif

                            @if(isset($payment->section))
                            <tr>
                                <th>@lang('localizationkeys.Section')</th>
                                <td>= {{ $payment->section->section_name }}</td>
                            </tr>
                            @endif

                            <tr>
                                <th>@lang('localizationkeys.PayMonth')</th>
                                <td>= {{ \Carbon\Carbon::parse($payment->payment_date)->format('M-Y') }}</td>
                            </tr>

                            <tr>
                                <th>@lang('localizationkeys.PayDate')</th>
                                <td>= {{ \Carbon\Carbon::parse($payment->created_at)->format('d-m-Y H:m:s') }}</td>
                            </tr>

                            @if(isset($payment->ferry_take_fees) && $payment->ferry_take_fees > 0)
                            <tr>
                                <th>@lang('localizationkeys.FerryTakeAmount')</th>
                                <td>= {{ number_format($payment->ferry_take_fees) }}</td>
                            </tr>
                            @endif

                            @if(isset($payment->hostel_stay_fees) && $payment->hostel_stay_fees > 0)
                            <tr>
                                <th>@lang('localizationkeys.HostelStayAmount')</th>
                                <td>= {{ number_format($payment->hostel_stay_fees) }}</td>
                            </tr>
                            @endif
                            <tr>
                                <th>@lang('localizationkeys.SchoolFeesAmount')</th>
                                <td>= {{ number_format($payment->class->class_fees) }}</td>
                            </tr>

                            <tr>
                                <th>@lang('localizationkeys.TotalAmount')</th>
                                <td>= {{ number_format($payment->amount) }}</td>
                            </tr>

                            <tr>
                                <th>@lang('localizationkeys.Method')</th>
                                <td>= {{ $payment->payment_method }}</td>
                            </tr>

                            <tr>
                                <th>@lang('localizationkeys.ReferenceNo')</th>
                                <td>= {{ $payment->reference_no }}</td>
                            </tr>

                            <tr>
                                <th>@lang('localizationkeys.Status')</th>
                                <td>= {{ ucfirst($payment->fees_status) }}</td>
                            </tr>

                            <tr>
                                <th>@lang('localizationkeys.Remarks')</th>
                                <td>= {{ ucfirst($payment->remarks) }}</td>
                            </tr>

                            @if($payment->event_image_url)
                            <tr>
                                <th>@lang('localizationkeys.ReceivedImg')</th>
                                <td>= <a href="{{ $payment->event_image_url }}" target="_blank">@lang('localizationkeys.View')</a></td>
                            </tr>
                            @endif
                        </tbody>
                    </table>
                </div>
            </div>

            <a href="{{ url()->previous() }}" class="btn btn-outline-primary mt-3">
                @lang('localizationkeys.BackToList')
            </a>
        </div>
    </div>
</div>
@endsection
